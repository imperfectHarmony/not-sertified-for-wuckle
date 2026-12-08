using System.Collections.Generic;
using System.Linq;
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
    }
}
