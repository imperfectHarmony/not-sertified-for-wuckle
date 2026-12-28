using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Standards
{
    public static class CachexicInstinct
    {
        private static PerkDefinition? instance;

        public static PerkDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Cachexic Instinct";
            perk.id = "nefariouswucklemod_cachexicinstinct_perk";
            perk.description = """
                (+)Buffs retain full potency until they expire.
                """;
            perk.flavorText =
                "Artificial extension of the latent phase may have adverse effects. Consult your supervisor if you feel any unusual symptoms.";
            perk.perkType = Perk.PerkType.orange;
            perk.canStack = false;
            perk.stackMax = 1;
            perk.useBuff = false;
            perk.modules = new List<PerkModule>();

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_cachexicinstinct_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "buffTimeMult",
                        maxAmount = -0.4f,
                        amount = -0.4f,
                    },
                },
            };

            perk.cost = 10;

            PerkDefinition.FetchVanillaPerkAssets("Perk_ConsumptiveReflex", perk);

            instance = new PerkDefinition(perk);
            return instance;
        }

        [HarmonyPatch(typeof(BuffContainer), nameof(BuffContainer.Update))]
        public static class CachexicBuffPatch
        {
            static void Postfix(BuffContainer __instance)
            {
                ENT_Player player = ENT_Player.playerObject;

                if (player == null || player.curBuffs == null)
                    return;

                if (!player.curBuffs.currentBuffs.Contains(__instance))
                    return;

                bool hasCachexic = player.perks.Any(perk =>
                    perk != null && perk.id == "nefariouswucklemod_cachexicinstinct_perk"
                );

                if (!hasCachexic)
                    return;

                if (__instance.buffTime <= 0f)
                    return;

                if (__instance.buffs == null)
                    return;

                foreach (BuffContainer.Buff buff in __instance.buffs)
                {
                    Debug.Log(
                        $"[Cachexic] {buff.id} | "
                            + $"Amount: {buff.amount} | "
                            + $"Max: {buff.maxAmount} | "
                            + $"Time: {__instance.buffTime}"
                    );

                    buff.amount = buff.maxAmount;
                }
            }
        }

        [HarmonyPatch(
            typeof(SpawnTable.SpawnSettings),
            nameof(SpawnTable.SpawnSettings.GetEffectiveSpawnChance)
        )]
        public static class CachexicSpawnPatch
        {
            [HarmonyPostfix]
            static void Postfix(SpawnTable.SpawnSettings __instance, ref float __result)
            {
                if (instance == null || __instance == null)
                    return;

                if (__instance != instance.Perk.spawnSettings)
                    return;

                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                    return;

                if (player.HasPerk("Perk_MetabolicStasis"))
                {
                    Debug.Log("[NefariousWuckleMod] [CachexicInstinct] Spawn rate boosted");
                    __result *= 5f;
                }
            }
        }
    }
}
