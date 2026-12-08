using System.Collections.Generic;
using HarmonyLib;

namespace NefariousWuckleMod.Patches
{
    [HarmonyPatch(typeof(Perk), nameof(Perk.GetTitle))]
    public static class PerkTitleColorsPatch
    {
        private static readonly Dictionary<string, string> Colors = new()
        {
            { "combination", "#B56CFF" },
        };

        private static readonly Dictionary<string, string> Prefixes = new()
        {
            { "combination", "Combination" },
        };

        private static readonly Dictionary<string, string> PrefixColors = new()
        {
            { "combination", "#808080" },
        };

        private static readonly Dictionary<string, bool> Shimmers = new()
        {
            { "combination", true },
        };

        private static readonly Dictionary<string, bool> Shakes = new() { { "combination", true } };

        [HarmonyPostfix]
        public static void Postfix(Perk __instance, bool includeColor, ref string __result)
        {
            if (!includeColor || __instance?.tags == null)
                return;

            foreach (string tag in __instance.tags)
            {
                if (Colors.TryGetValue(tag, out string color))
                {
                    Prefixes.TryGetValue(tag, out string prefix);
                    PrefixColors.TryGetValue(tag, out string prefixColor);

                    bool shimmer = Shimmers.TryGetValue(tag, out bool s) && s;
                    bool shake = Shakes.TryGetValue(tag, out bool sh) && sh;

                    string title = __instance.title;

                    if (shake)
                        title = $"<shake a=0.01>{title}</shake>";

                    if (shimmer)
                        title = $"<shimmer s=0.1>{title}</shimmer>";

                    __result =
                        $"<color={prefixColor}>{prefix}</color>\n"
                        + $"<color={color}>{title}</color>";

                    return;
                }
            }
        }
    }
}
