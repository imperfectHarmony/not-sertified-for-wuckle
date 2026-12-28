using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using NefariousWuckleMod.Loaders;
using NefariousWuckleMod.Patches;
using NefariousWuckleMod.Perks.Combinations;
using UnityEngine;

namespace NefariousWuckleMod.MonoBehaviours
{
    public class CombinationManager : MonoBehaviour
    {
        private float checkTimer;
        private ENT_Player? player;

        private void Update()
        {
            checkTimer += Time.deltaTime;

            if (checkTimer < 0.5f)
                return;

            checkTimer = 0f;

            player = ENT_Player.GetPlayer();

            if (player == null)
                return;

            CheckCombinations();
        }

        private void CheckCombinations()
        {
            foreach (ComboDefinition combo in ComboPerkLoader.comboPerks)
            {
                if (combo == null || combo.Perk == null)
                    continue;

                if (player == null)
                    continue;

                if (player.HasPerk(combo.Perk.id))
                    continue;

                Perk? firstPerk = combo
                    .FirstSlotPerks.Select(id => player.GetPerk(id))
                    .FirstOrDefault(perk => perk != null);

                if (firstPerk == null)
                    continue;

                Perk? secondPerk = combo
                    .SecondSlotPerks.Select(id => player.GetPerk(id))
                    .FirstOrDefault(perk => perk != null);

                if (secondPerk == null)
                    continue;

                if (firstPerk == secondPerk)
                    continue;

                Debug.Log(
                    $"[NefariousWuckleMod] [Combinations] " + $"Triggered: {combo.Perk.title}"
                );

                var prerequisites = combo.FirstSlotPerks.Concat(combo.SecondSlotPerks).Distinct();

                foreach (string id in prerequisites)
                {
                    if (combo.PreservedPerks.Contains(id))
                        continue;

                    Perk perk = player.GetPerk(id);

                    if (perk != null)
                        player.RemovePerk(perk);
                }

                player.AddPerk(combo.Perk);

                AudioClip? mergeSuccessClip = UtilFunctions.FindAudioClip("perk_loss");

                if (mergeSuccessClip != null)
                {
                    AudioManager.PlaySound(mergeSuccessClip, player.transform.position, 0.5f);
                }

                NoticeFunction.ShowNotice(
                    "<shake a=0.01>Something within you has changed.</shake>",
                    fontSize: 24,
                    color: "#808080",
                    fadeInDuration: 0.5f,
                    fadeOutDuration: 0.5f
                );

                Debug.Log($"[NefariousWuckleMod] [Combinations] " + $"Awarded {combo.Perk.title}!");
            }
        }

        [HarmonyPatch(typeof(Perk), nameof(Perk.GetDescription))]
        public static class ComboDescriptionPatch
        {
            private static Perk? FindPerk(string id)
            {
                ENT_Player? player = ENT_Player.GetPlayer();

                Perk? ownedPerk = player?.GetPerk(id);

                if (ownedPerk != null)
                    return ownedPerk;

                var vanillaDatabase = CL_AssetManager.GetFullCombinedAssetDatabase();

                if (vanillaDatabase != null && vanillaDatabase.perkAssets != null)
                {
                    return vanillaDatabase.perkAssets.FirstOrDefault(p => p != null && p.id == id);
                }

                return Resources
                    .FindObjectsOfTypeAll<Perk>()
                    .FirstOrDefault(perk => perk != null && perk.id == id);
            }

            private static string GetPerkTitle(string id)
            {
                Perk? perk = FindPerk(id);

                return perk != null ? perk.GetTitle(includeColor: true) : id;
            }

            [HarmonyPostfix]
            public static void Postfix(Perk __instance, ref string __result)
            {
                ENT_Player? player = ENT_Player.GetPlayer();

                if (player == null || __instance == null)
                    return;

                List<string> hints = new();

                foreach (var combo in ComboPerkLoader.comboPerks)
                {
                    if (combo?.Perk == null)
                        continue;

                    if (player.HasPerk(combo.Perk.id))
                        continue;

                    bool isFirst = combo.FirstSlotPerks.Contains(__instance.id);
                    bool isSecond = combo.SecondSlotPerks.Contains(__instance.id);

                    if (!isFirst && !isSecond)
                        continue;

                    IEnumerable<string> oppositeSlot = isFirst
                        ? combo.SecondSlotPerks
                        : combo.FirstSlotPerks;

                    List<Perk> ownedPrerequisites = oppositeSlot
                        .Select(id => player.GetPerk(id))
                        .Where(perk => perk != null)
                        .ToList();

                    if (ownedPrerequisites.Count > 0)
                    {
                        foreach (Perk owned in ownedPrerequisites)
                        {
                            hints.Add(
                                $"<shake a=0.01><color=#808080>(+)Will combine with {owned.GetTitle(includeColor: true)} "
                                    + $"to create {combo.Perk.GetTitle(includeColor: true)}.</color></shake>"
                            );
                        }
                    }
                    else
                    {
                        List<string> alternatives = oppositeSlot
                            .Select(GetPerkTitle)
                            .Distinct()
                            .ToList();

                        if (alternatives.Count == 0)
                            continue;

                        hints.Add(
                            "<shake a=0.01><color=#808080>(+)Can combine with: "
                                + string.Join(", ", alternatives)
                                + ".</color></shake>"
                        );
                    }
                }

                if (hints.Count == 0)
                    return;

                string formattedHints = DescriptionRegistry.FormatDescription(
                    string.Join("\n", hints.Distinct())
                );

                __result += "\n\n" + formattedHints;
            }
        }
    }
}
