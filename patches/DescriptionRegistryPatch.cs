using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using HarmonyLib;

namespace NefariousWuckleMod.Patches
{
    public static class DescriptionRegistry
    {
        private static readonly Dictionary<string, Func<ENT_Player?, string>> handlers = new();

        private static readonly Dictionary<string, Func<ENT_Player?, string>> perkDescriptions =
            new();

        public static void Register(string key, Func<ENT_Player?, string> handler)
        {
            handlers[key] = handler;
        }

        public static string Resolve(string key, ENT_Player? player)
        {
            return handlers.TryGetValue(key, out var handler) ? handler(player) : "";
        }

        public static void RegisterPerkDescription(string perkId, Func<ENT_Player?, string> handler)
        {
            perkDescriptions[perkId] = handler;
        }

        public static string ResolvePerkDescription(string perkId, ENT_Player? player)
        {
            return perkDescriptions.TryGetValue(perkId, out var handler) ? handler(player) : "";
        }

        public static string FormatDescription(string text, bool includeColorTags = true)
        {
            if (includeColorTags)
            {
                text = text.Replace("(+)", "<color=\"grey\">+ </color>");
                text = text.Replace("(-)", "<color=#915757>- </color>");
            }

            text = DarkMachineFunctions.ProcessText(text, repeat: true, "dm\\{(.*?)\\}");

            return text.Trim();
        }
    }

    [HarmonyPatch(typeof(Perk), nameof(Perk.GetDescription))]
    public static class PerkDescriptionPatch
    {
        private static readonly Regex placeholderRegex = new(@"<custom:(.*?)>");

        [HarmonyPostfix]
        public static void Postfix(Perk __instance, ref string __result)
        {
            ENT_Player? player = ENT_Player.GetPlayer();

            __result = placeholderRegex.Replace(__result, match =>
            {
                string key = match.Groups[1].Value;
                string replacement = DescriptionRegistry.Resolve(key, player);

                return string.IsNullOrWhiteSpace(replacement) ? "" : "\n" + replacement;
            });

            string extraText = DescriptionRegistry.ResolvePerkDescription(__instance.id, player);

            if (!string.IsNullOrWhiteSpace(extraText))
                __result += "\n\n" + extraText;

            __result = __result.Trim();
        }
    }
}
