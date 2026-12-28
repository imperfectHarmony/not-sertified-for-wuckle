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
                (+){be_speed%}% increased walking and jumping speed.
                <color=#ED4040>(+)Converts health to stamina when exhausted.</color>
                <color=#ED4040>(+)Converts stamina to health when critically injured.</color>
                """;
            perk.flavorText =
                "The human body is capable of extraordinary things. Unfortunately, it was never designed to do them all at once.";
            perk.perkType = Perk.PerkType.unstable;
            perk.canStack = true;
            perk.stackMax = 3;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Linear(0f, 1f, 1f, 0.5f);
            perk.modules = new List<PerkModule>
            {
                new BleedingEdgePerkModule(),
                new BleedingEdgeDescriptionModule(),
            };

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

        [System.Serializable]
        public class BleedingEdgePerkModule : PerkModule
        {
            private Perk bleedingEdge = null!;

            // at x% the conversion starts
            private const float HealthThreshold = 0.15f;
            private const float StaminaThreshold = 0.5f;

            private const float StaminaRestoreRate = 1.5f;
            private const float HealthRestoreRate = 0.4f;

            private const float HealthPerStamina = 0.5f;

            private int lastSelectedHand = 1;

            private int GetHandWithMoreStamina(ENT_Player player)
            {
                float left = player.hands[0].gripStrength;
                float right = player.hands[1].gripStrength;

                if (Mathf.Approximately(left, right))
                {
                    lastSelectedHand = 1 - lastSelectedHand;
                    return lastSelectedHand;
                }

                return left > right ? 0 : 1;
            }

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);
                bleedingEdge = p;
            }

            public override void Update()
            {
                ENT_Player? player = ENT_Player.GetPlayer();

                if (player == null || bleedingEdge == null)
                    return;

                float multiplier = bleedingEdge.GetStackEvaluationMultiplier();
                float delta = Time.deltaTime;

                if (player.health < player.maxHealth * HealthThreshold)
                {
                    ConvertStaminaToHealth(player, multiplier, delta);
                    return;
                }

                float maxLeft = player.GetCurrentGripStrengthTimer(0);
                float maxRight = player.GetCurrentGripStrengthTimer(1);

                bool leftLow = player.hands[0].gripStrength < maxLeft * StaminaThreshold;
                bool rightLow = player.hands[1].gripStrength < maxRight * StaminaThreshold;

                if (leftLow || rightLow)
                    ConvertHealthToStamina(player, multiplier, delta);
            }

            private void ConvertHealthToStamina(ENT_Player player, float multiplier, float delta)
            {
                if (player.health <= 1f)
                    return;

                int hand = GetHandWithMoreStamina(player);

                float maximum = player.GetCurrentGripStrengthTimer(hand);
                float current = player.hands[hand].gripStrength;

                float missing = maximum - current;

                float stamina = Mathf.Min(StaminaRestoreRate * multiplier * delta, missing);

                float healthCost = stamina * HealthPerStamina;

                healthCost = Mathf.Min(healthCost, player.health - 1f);

                if (healthCost <= 0f)
                    return;

                stamina = healthCost / HealthPerStamina;

                player.Damage(
                    Damageable.DamageInfo.CreateDamageInfo(
                        healthCost,
                        "bleeding_edge",
                        new List<string> { "dontkill", "NoEffects" }
                    )
                );

                player.hands[hand].AddGripStrength(stamina);
            }

            private void ConvertStaminaToHealth(ENT_Player player, float multiplier, float delta)
            {
                if (player.health >= player.maxHealth)
                    return;

                int hand = GetHandWithMoreStamina(player);

                float current = player.hands[hand].gripStrength;

                float stamina = Mathf.Min(StaminaRestoreRate * multiplier * delta, current);

                if (stamina <= 0f)
                    return;

                float healing = stamina * HealthRestoreRate;

                player.hands[hand].AddGripStrength(-stamina);
                player.Heal(healing);
            }

            public override void OnDestroy(Perk p)
            {
                base.OnDestroy(p);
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
