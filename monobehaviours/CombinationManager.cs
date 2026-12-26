using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using NefariousWuckleMod.Loaders;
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

                // AudioClip? mergeSuccessClip = UtilFunctions.FindAudioClip("unstableComp_upgrade");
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
            [HarmonyPostfix]
            public static void Postfix(Perk __instance, ref string __result)
            {
                ENT_Player? player = ENT_Player.GetPlayer();

                if (player == null)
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

                    bool hasFirst = combo.FirstSlotPerks.Any(id => player.HasPerk(id));

                    bool hasSecond = combo.SecondSlotPerks.Any(id => player.HasPerk(id));

                    if (hasFirst && hasSecond)
                        continue;

                    if (!hasFirst && !hasSecond)
                    {
                        hints.Add(
                            "(+)<shake a=0.01>Can synthesise into something greater.</shake>"
                        );
                    }
                    else if (isFirst && hasSecond || isSecond && hasFirst)
                    {
                        hints.Add(
                            $"(+)<shake a=0.01>Obtaining this perk will synthesise into {combo.Perk.GetTitle()}.</shake>"
                        );
                    }
                }

                if (hints.Count == 0)
                    return;

                __result += "\n\n" + string.Join("\n", hints.Distinct());
            }
        }
    }
}
