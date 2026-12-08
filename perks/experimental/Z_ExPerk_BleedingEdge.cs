using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Experimentals
{
    public static class BleedingEdge
    {
        private static ExperimentalDefinition? instance;

        public static ExperimentalDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Bleeding Edge";
            perk.id = "nefariouswucklemod_bleedingedge_experimental";
            perk.description = """
                (+) {be_speed%}% increased walking and jumping speed.
                (+) Below half stamina, regenerates an additional {be_regen} stamina per second.
                <color=#ED4040>(-) Drains {be_health_cost} health per second.</color>
                """;
            perk.flavorText = "Progress, especially at a cost.";
            perk.perkType = Perk.PerkType.unstable;
            perk.canStack = true;
            perk.stackMax = 3;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Linear(0f, 1f, 1f, 0.5f);
            perk.modules = new List<PerkModule> { new BleedingEdgeDescriptionModule() };

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T1_MetabolicOverdrive", perk);

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_bleedingedge_experimental_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "addSpeed",
                        maxAmount = 0.1f,
                        amount = 0.1f,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addJump",
                        maxAmount = 0.1f,
                        amount = 0.1f,
                    },
                },
            };

            perk.tags.Add("unstable-mixed");

            instance = new ExperimentalDefinition(perk);
            return instance;
        }

        [HarmonyPatch(typeof(ENT_Player), "Update")]
        public static class BleedingEdgeStaminaRegenPatch
        {
            private static float damage;

            [HarmonyPostfix]
            public static void Postfix(ENT_Player __instance)
            {
                if (!__instance.HasPerk("nefariouswucklemod_bleedingedge_experimental"))
                    return;

                float maxLeft = __instance.GetCurrentGripStrengthTimer(0);
                float maxRight = __instance.GetCurrentGripStrengthTimer(1);

                bool leftLow = __instance.hands[0].gripStrength < maxLeft * 0.5f;
                bool rightLow = __instance.hands[1].gripStrength < maxRight * 0.5f;

                if (!leftLow && !rightLow)
                    return;

                if (__instance.health <= 1f)
                    return;

                Perk bleedingEdge = __instance.GetPerk(
                    "nefariouswucklemod_bleedingedge_experimental"
                );

                float multiplier = bleedingEdge.GetStackEvaluationMultiplier();

                float conversion = multiplier * Time.deltaTime;

                damage += conversion;

                if (damage >= 1.0f)
                {
                    __instance.Damage(
                        Damageable.DamageInfo.CreateDamageInfo(
                            damage,
                            "bleeding_edge",
                            new List<string> { "dontkill" }
                        )
                    );

                    damage = 0;
                }

                if (leftLow)
                    __instance.hands[0].AddGripStrength(2f * conversion);

                if (rightLow)
                    __instance.hands[1].AddGripStrength(2f * conversion);
            }
        }

        [System.Serializable]
        private class BleedingEdgeDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (
                    key != "be_speed"
                    && key != "be_jump"
                    && key != "be_regen"
                    && key != "be_health_cost"
                )
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_bleedingedge_experimental");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                switch (key)
                {
                    case "be_speed":
                    case "be_jump":
                        return 0.1f * multiplier;

                    case "be_regen":
                        return 2f * multiplier;

                    case "be_health_cost":
                        return 1f * multiplier;

                    default:
                        return float.NaN;
                }
            }
        }
    }
}
