using System;
using UnityEngine;

namespace NefariousWuckleMod.Perks
{
    public class PerkDefinition
    {
        public Perk Perk { get; set; }

        public PerkDefinition(Perk perk, Perk.PerkPool? defaultPool = Perk.PerkPool.standard)
        {
            Perk = perk;

            if (perk == null)
                throw new ArgumentNullException(nameof(perk));

            Perk.buff ??= new BuffContainer
            {
                id = Perk.id + "_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>(),
            };

            if (defaultPool.HasValue)
                Perk.spawnPool = defaultPool.Value;

            Perk.spawnSettings ??= new SpawnTable.SpawnSettings
            {
                spawnChance = NefariousPlugin.BasePerkChance.Value,
                chanceMultiplier = 1f,
                useProgressionUnlock = false,
                unlockName = "",
                useXP = false,
                useDifficulty = false,
                useAscent = false,
                useFlags = false,
                useStats = false,
                checkStatList = false,
                useHardMode = false,
            };

            Perk.multiplierCurve ??= AnimationCurve.Constant(0f, 1f, 1f);

            Perk.unlockProgressionID ??= "";

            if (string.IsNullOrEmpty(Perk.name))
                Perk.name = Perk.title;
        }

        public static void FetchVanillaPerkAssets(string perkID, Perk perk)
        {
            var vanillaDatabase = CL_AssetManager.GetFullCombinedAssetDatabase();

            if (vanillaDatabase != null && vanillaDatabase.perkAssets != null)
            {
                Perk targetPerk = vanillaDatabase.perkAssets.FirstOrDefault(p =>
                    p != null && p.id == perkID
                );

                if (targetPerk == null)
                    return;

                perk.icon = targetPerk.icon;
                perk.perkCard = targetPerk.perkCard;
                perk.perkFrame = targetPerk.perkFrame;
            }
        }

        public static float GetProjectedStackMultiplier(Perk perk)
        {
            int projectedStacks = Mathf.Clamp(perk.GetStackAmount() + 1, 1, perk.stackMax);

            float multiplier = 1f;

            for (int i = 1; i < projectedStacks; i++)
            {
                multiplier += perk.multiplierCurve.Evaluate((float)i / perk.stackMax);
            }

            return multiplier;
        }
    }
}
