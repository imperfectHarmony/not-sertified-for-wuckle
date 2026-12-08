using BepInEx;
using HarmonyLib;
using NefariousWuckleMod.Perks;
using NefariousWuckleMod.Perks.Debuffs;
using NefariousWuckleMod.Perks.Modules;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Debuffs
{
    // previously Faustian Backlash
    public static class PeripheralWhiplash
    {
        private static DebuffDefinition? instance;

        private static float statReduction = 0.09f;
        private static float gravityIncrease = 0.05f;
        private static float massSpeedMultiplier = 0.05f;

        public static DebuffDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Peripheral Whiplash";
            perk.id = "nefariouswucklemod_peripheralwhiplash_debuff";
            perk.description = """
                Reeling from partial unprotected exposure to a periphery, your sense of time and space is ruined.
                Reduces maximum stamina, climbing, walking and jumping speed by {whiplash_generaldebuff%}%.
                Increases gravity by {whiplash_gravity%}%.
                The Mass moves {whiplash_massbuff%}% faster.
                """;
            perk.flavorText = """
                Should have taken your Cognitivol.
                """;
            perk.perkType = Perk.PerkType.delta;
            perk.cost = 1;
            perk.canStack = true;
            perk.stackMax = 99;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 1f);
            perk.modules = new List<PerkModule>
            {
                new WhiplashDescriptionModule(),
                new PerkModule_StackRemovalTimer
                {
                    duration = 210f,
                    removalTimerDisplayType = PerkModule_RemovalTimer
                        .RemovalTimerDisplayType
                        .minutes,
                    playHalfTimerSound = false,
                    playRemovalSound = true,
                },
                new WhiplashUpdateModule(),
            };

            PerkDefinition.FetchVanillaPerkAssets("Perk_FractalImplant", perk);

            instance = new DebuffDefinition(perk);

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_peripheralwhiplash_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "addStamina",
                        maxAmount = -statReduction,
                        amount = -statReduction,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addClimb",
                        maxAmount = -statReduction,
                        amount = -statReduction,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addSpeed",
                        maxAmount = -statReduction,
                        amount = -statReduction,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addGravity",
                        maxAmount = gravityIncrease,
                        amount = gravityIncrease,
                    },
                    new BuffContainer.Buff
                    {
                        id = "massSpeedMult",
                        maxAmount = massSpeedMultiplier,
                        amount = massSpeedMultiplier,
                    },
                },
            };
            return instance;
        }

        [Serializable]
        private class WhiplashUpdateModule : PerkModule
        {
            private Perk? perk;
            private ENT_Player? player;

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);

                if (p != null)
                {
                    perk = p;
                }

                if (ENT_Player.GetPlayer() != null)
                {
                    player = ENT_Player.GetPlayer();
                }
            }

            private float GetResistanceMultiplier()
            {
                if (player == null)
                    return 1f;

                float resistance = 0f;

                if (player.HasPerk("Perk_U_T3_PeripheralBinding"))
                    resistance += 0.25f;

                if (player.HasPerk("nefariouswucklemod_peripheraldosing_perk"))
                    resistance += 0.10f;

                return 1f - resistance;
            }

            private void UpdateBuffSeverity()
            {
                if (perk == null || perk.buff == null)
                    return;

                float resistance = GetResistanceMultiplier();

                foreach (BuffContainer.Buff buff in perk.buff.buffs)
                {
                    switch (buff.id)
                    {
                        case "addStamina":
                        case "addClimb":
                        case "addSpeed":
                            buff.maxAmount = -statReduction * resistance;
                            buff.amount = -statReduction * resistance;
                            break;

                        case "addGravity":
                            buff.maxAmount = gravityIncrease * resistance;
                            buff.amount = gravityIncrease * resistance;
                            break;

                        case "massSpeedMult":
                            buff.maxAmount = massSpeedMultiplier * resistance;
                            buff.amount = massSpeedMultiplier * resistance;
                            break;
                    }
                }
            }

            public override void Update()
            {
                base.Update();

                if (player == null || perk == null)
                    return;

                UpdateBuffSeverity();
            }
        }

        [Serializable]
        private class WhiplashDescriptionModule : PerkModule
        {
            private Perk? perk;
            private ENT_Player? player;

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);

                if (p != null)
                {
                    perk = p;
                }

                if (ENT_Player.GetPlayer() != null)
                {
                    player = ENT_Player.GetPlayer();
                }
            }

            public override float GetStatBuff(string key, bool total = false)
            {
                if (
                    key != "whiplash_stamina"
                    && key != "whiplash_climb"
                    && key != "whiplash_speed"
                    && key != "whiplash_generaldebuff"
                    && key != "whiplash_gravity"
                    && key != "whiplash_massbuff"
                )
                    return float.NaN;

                // ENT_Player player = ENT_Player.GetPlayer();

                // Perk? perk = player?.GetPerk("nefariouswucklemod_faustianbacklash_debuff");

                float multiplier =
                    (
                        perk == null ? 1f
                        : total ? perk.GetStackEvaluationMultiplier()
                        : PerkDefinition.GetProjectedStackMultiplier(perk)
                    ) * GetResistanceMultiplier();

                switch (key)
                {
                    case "whiplash_stamina":
                    case "whiplash_climb":
                    case "whiplash_speed":
                    case "whiplash_generaldebuff":
                        return statReduction * multiplier;

                    case "whiplash_gravity":
                        return gravityIncrease * multiplier;

                    case "whiplash_massbuff":
                        return massSpeedMultiplier * multiplier;

                    default:
                        return float.NaN;
                }
            }

            private float GetResistanceMultiplier()
            {
                if (player == null)
                    return 1f;

                float resistance = 0f;

                if (player.HasPerk("Perk_U_T3_PeripheralBinding"))
                    resistance += 0.25f;

                if (player.HasPerk("nefariouswucklemod_peripheraldosing_perk"))
                    resistance += 0.10f;

                return 1f - resistance;
            }
        }
    }
}
