using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using HarmonyLib;
using RoslynCSharp.Compiler;
using XRL;

namespace QuickModLoader
{
    // The game builds every mod from its source at every start, one after another, which takes minutes with some eighty of them. It
    // writes what comes out to disk and never looks at it again. This takes that, as long as building would give the same.
    // The game applies the patches of a mod right after building it, so the one that loads first has a say over the others.
    [HarmonyPatch(typeof(ModInfo), nameof(ModInfo.TryBuildAssembly))]
    internal static class Keep
    {
        private static bool Prefix(ModInfo __instance, RoslynCSharpCompiler Service, ref Assembly Assembly, ref bool __result, out string __state)
        {
            __state = null;
            if (Service.GenerateInMemory) return true;
            string built = Built(__instance, Service);
            try
            {
                __state = Source(__instance, Service);
                if (!Holds(built, __state)) return true;
                Assembly = __instance.Assembly = Assembly.Load(new AssemblyName { CodeBase = built });
                Service.ReferenceAssemblies.Add(AssemblyReference.FromNameOrFile(built));
                __instance.Settings.Failed = false;
                Logger.buildLog.Info("Kept from an earlier start");
                __instance.ApplyHarmonyPatches();
                __state = null;
                __result = true;
                return false;
            }
            catch (Exception trouble)
            {
                // Better slow than without a mod.
                Logger.buildLog.Info("Not kept: " + trouble.Message);
                return true;
            }
        }

        private static void Postfix(ModInfo __instance, RoslynCSharpCompiler Service, bool __result, string __state)
        {
            if (!__result || __state == null) return;
            try
            {
                string built = Built(__instance, Service);
                var uses = __instance.Assembly.GetReferencedAssemblies().Select(name => name.Name).ToList();
                var others = ModManager.ModAssemblies.Where(other => uses.Contains(other.GetName().Name)).Select(Identity);
                File.WriteAllLines(Note(built), new[] { __state, Hash(File.ReadAllBytes(built)) }.Concat(others));
            }
            catch (Exception trouble)
            {
                // An error here would cost the mod, which is there; without a note it is only built again.
                Logger.buildLog.Info("No note: " + trouble.Message);
            }
        }

        // The same source, the very file that came out of it, and the mods it was built upon are the ones that are loaded now.
        private static bool Holds(string built, string source)
        {
            if (!File.Exists(built) || !File.Exists(Note(built))) return false;
            var note = File.ReadAllLines(Note(built));
            return note.Length > 1 && note[0] == source && note[1] == Hash(File.ReadAllBytes(built)) &&
                note.Skip(2).All(ModManager.ModAssemblies.Select(Identity).Contains);
        }

        private static string Identity(Assembly mod) => mod.GetName().Name + " " + mod.ManifestModule.ModuleVersionId;

        private static string Built(ModInfo mod, RoslynCSharpCompiler service) => Path.Combine(service.OutputDirectory, mod.ID + service.DefaultOutputExtension);

        private static string Note(string built) => built + ".source";

        // All that goes into building it: the game, the files, and which of the defined symbols they mention.
        private static string Source(ModInfo mod, RoslynCSharpCompiler service)
        {
            var all = new StringBuilder(typeof(ModInfo).Assembly.ManifestModule.ModuleVersionId.ToString());
            foreach (var file in mod.Files)
                if (file.Type == ModFileType.CSharp) all.Append('\n').Append(file.OriginalName).Append('\n').Append(File.ReadAllText(file.OriginalName));
            string text = all.ToString();
            foreach (string symbol in service.DefineSymbols.Distinct().OrderBy(name => name, StringComparer.Ordinal))
                if (text.Contains(symbol)) all.Append('\n').Append(symbol);
            return Hash(Encoding.UTF8.GetBytes(all.ToString()));
        }

        private static string Hash(byte[] content)
        {
            using var hash = SHA256.Create();
            return Convert.ToBase64String(hash.ComputeHash(content));
        }
    }
}
