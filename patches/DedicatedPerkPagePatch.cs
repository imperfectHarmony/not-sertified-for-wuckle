using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Patches
{
    public static class DedicatedPerkPagePatch
    {
        private static readonly Dictionary<int, string[]> PageTags = new()
        {
            { 0, new[] { "standard" } },
            { 1, new[] { "unstable" } },
        };

        [HarmonyPatch(typeof(App_PerkPage), "GenerateCards")]
        public static class ExtraPerkCardPatch
        {
            private static readonly FieldInfo CardsField = AccessTools.Field(
                typeof(App_PerkPage),
                "cards"
            );

            [HarmonyPostfix]
            public static void Postfix(App_PerkPage __instance, bool __0)
            {
                bool refresh = __0;

                if (!refresh)
                    PerkDatabase.ClearHashSet();

                if (!NefariousPlugin.DedicatedPerkPage.Value)
                    return;

                if (__instance == null)
                    return;

                if (!PageTags.TryGetValue((int)__instance.perkPageType, out string[] tags))
                    return;

                Debug.Log(
                    $"[NefariousWuckleMod] GenerateCards called. "
                        + $"PerkPageType: {(int)__instance.perkPageType}"
                );

                var cards = CardsField.GetValue(__instance) as List<App_PerkPage_Card>;

                if (cards == null)
                    return;

                Perk? extraPerk = PerkDatabase.GetRandomPerk(tags);

                if (extraPerk == null)
                {
                    Debug.LogWarning(
                        "[NefariousWuckleMod] No eligible perks for page type "
                            + $"{(int)__instance.perkPageType}"
                    );
                    return;
                }

                App_PerkPage_Card newCard = UnityEngine.Object.Instantiate(
                    __instance.cardAsset,
                    __instance.cardParent.position,
                    Quaternion.identity,
                    __instance.cardParent
                );

                newCard.Initialize(__instance, extraPerk);
                newCard.DeselectCard();
                cards.Add(newCard);

                Debug.Log(
                    $"[NefariousWuckleMod] Added dedicated perk card: " + $"{extraPerk.title}"
                );
            }
        }
    }
}
