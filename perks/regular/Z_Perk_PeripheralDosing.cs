using System.Reflection;
using BepInEx;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using NefariousWuckleMod.Perks.Modules;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Standards
{
    public static class PeripheralDosing
    {
        private static PerkDefinition? instance;

        public static PerkDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Peripheral Dosing";
            perk.id = "nefariouswucklemod_peripheraldosing_perk";
            perk.description = """
                (+)Double jumps temporarily reduce gravity.
                (+)Grants a double jump when first taking this perk.

                <custom:peripheral_dosing_brink>
                """;
            perk.flavorText = "Microdosing on Cognitivol is not recommended.";
            perk.perkType = Perk.PerkType.delta;
            perk.canStack = true;
            perk.stackMax = 3;
            perk.useBuff = false;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 0f);
            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_peripheraldosing_jump_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    // new BuffContainer.Buff
                    // {
                    //     id = "addExtraJumps",
                    //     maxAmount = 1f,
                    //     amount = 1f,
                    // },
                },
            };

            perk.modules = new List<PerkModule> { new DosingPerkModule() };
            perk.cost = 15;

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T3_PeripheralBinding", perk);

            instance = new PerkDefinition(perk);
            EventRegistry.Add(RegisterEvents);
            return instance;
        }

        public static void RegisterEvents()
        {
            ExtraJumpEvents.OnExtraJump -= HandleExtraJump;
            ExtraJumpEvents.OnExtraJump += HandleExtraJump;
        }

        private static void HandleExtraJump(ENT_Player player)
        {
            if (!player.HasPerk("nefariouswucklemod_peripheraldosing_perk"))
                return;

            PDosingBuff(player);
        }

        public class DosingPerkModule : CustomDoubleJumpModule
        {
            public override bool ConsumeDoubleJump(out bool overrideForce)
            {
                bool success = base.ConsumeDoubleJump(out overrideForce);

                if (!success)
                    return false;

                PeripheralDosing.PDosingBuff(ENT_Player.GetPlayer());

                return true;
            }
        }

        public class DosingDescriptionModule : PerkModule
        {
            public override string GetDescriptionFromKey(string key)
            {
                if (key != "peripheral_dosing_brink")
                    return "";

                ENT_Player? player = ENT_Player.GetPlayer();

                if (player == null)
                    return " ";

                if (!player.HasPerk("nefariouswucklemod_thebrink_experimental"))
                    return " ";

                return "(+)Reduces the severity of Peripheral Whiplash.";
            }
        }

        public static void PDosingBuff(ENT_Player? player)
        {
            if (player == null)
                return;

            player.AddNewBuff(
                new BuffContainer
                {
                    id = "nefariouswucklemod_peripheraldosing_gravity_buff",
                    loseOverTime = true,
                    loseRate =
                        0.4f
                        / player.GetPerk("nefariouswucklemod_peripheraldosing_perk").stackAmount,
                    buffTime = 1f,
                    multiplier = 1f,
                    loseRateEffectedByPerks = false,
                    buffs = new List<BuffContainer.Buff>
                    {
                        new BuffContainer.Buff
                        {
                            id = "addGravity",
                            maxAmount = -0.6f,
                            amount = -0.6f,
                        },
                    },
                }
            );

            player.AddNewBuff(
                new BuffContainer
                {
                    id = "nefariouswucklemod_peripheraldosing_overlay_buff",
                    loseOverTime = true,
                    loseRate =
                        0.4f
                        / player.GetPerk("nefariouswucklemod_peripheraldosing_perk").stackAmount,
                    buffTime = 1f,
                    multiplier = 1f,
                    loseRateEffectedByPerks = false,
                    buffs = new List<BuffContainer.Buff>
                    {
                        new BuffContainer.Buff
                        {
                            id = "unbound",
                            maxAmount = player.HasPerk("nefariouswucklemod_cachexicinstinct_perk")
                                ? 0.4f
                                : 0.8f,
                            amount = player.HasPerk("nefariouswucklemod_cachexicinstinct_perk")
                                ? 0.4f
                                : 0.8f,
                        },
                    },
                }
            );
        }

        [HarmonyPatch(
            typeof(SpawnTable.SpawnSettings),
            nameof(SpawnTable.SpawnSettings.GetEffectiveSpawnChance)
        )]
        public static class PeripheralDosingSpawnChancePatch
        {
            [HarmonyPostfix]
            static void Postfix(SpawnTable.SpawnSettings __instance, ref float __result)
            {
                if (instance == null || __instance == null)
                    return;

                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                    return;
                if (!ReferenceEquals(__instance, instance.Perk.spawnSettings))
                    return;

                if (player.HasPerk("Perk_U_T3_PeripheralBinding"))
                {
                    Debug.Log("[PeripheralDosing] Spawn rate boosted!");
                    __result *= 5f;
                }
            }
        }
    }
}
