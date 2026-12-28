using System.Reflection;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using NefariousWuckleMod.Perks.Modules;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Combinations
{
    public static class ProprioceptiveDrift
    {
        private static ComboDefinition? instance;
        public static ProprioceptiveDriftDashModule? Module;

        public static ComboDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Proprioceptive Drift";
            perk.id = "nefariouswucklemod_proprioceptivedrift_perk";
            perk.description = """
                (+)Replaces your double jumps with an omnidirectional dash in the direction you are facing.
                (+)Dashes will redirect ALL momentum.
                (+)Grants a double jump.
                (-)-15% reach.
                """;
            perk.flavorText = "Fly me to the moon, let me play among the stars.";
            perk.perkType = Perk.PerkType.delta;
            perk.canStack = false;
            perk.stackMax = 1;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 1f);

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_proprioceptivedrift_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "addAirControl",
                        maxAmount = 0.25f,
                        amount = 0.25f,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addReach",
                        maxAmount = -0.15f,
                        amount = -0.15f,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addStaminaAfterExtraJump",
                        maxAmount = -0.5f,
                        amount = -0.5f,
                    },
                },
            };

            perk.modules = new List<PerkModule>
            {
                new ProprioceptiveDriftDashModule(),
                new ProprioceptiveDriftJumpModule(),
            };
            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T1_EmployeeMotivator", perk);
            instance = new ComboDefinition(
                perk,
                new[] { "Perk_U_T3_UnstoppableConviction" },
                new[] { "Perk_RabbitDNA", "Perk_U_T2_PulseBladder" }
            );

            EventRegistry.Add(RegisterEvents);
            return instance;
        }

        public static void RegisterEvents()
        {
            ExtraJumpEvents.OnExtraJumpWithVelocity -= HandleExtraJump;
            ExtraJumpEvents.OnExtraJumpWithVelocity += HandleExtraJump;
        }

        private static void HandleExtraJump(ENT_Player player, Vector3? originalVelocity)
        {
            if (!player.HasPerk("nefariouswucklemod_proprioceptivedrift_perk"))
                return;

            Module?.Dash(player, originalVelocity);
        }

        public class ProprioceptiveDriftDashModule : PerkModule
        {
            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);
                Module = this;
            }

            private static readonly FieldInfo VelocityField = AccessTools.Field(
                typeof(ENT_Player),
                "vel"
            );

            public void Dash(ENT_Player player, Vector3? originalVelocity = null)
            {
                if (VelocityField == null || player == null)
                    return;

                Vector3 direction = player.cam.transform.forward.normalized;

                Vector3 currentVelocity = (Vector3)VelocityField.GetValue(player);

                Vector3 velocity = currentVelocity;

                if (originalVelocity.HasValue)
                {
                    Vector3 original = originalVelocity.Value;
                    Vector3 jumpImpulse =
                        currentVelocity
                        - new Vector3(original.x, Mathf.Max(original.y, 0f), original.z);

                    float speed = original.magnitude + jumpImpulse.magnitude;

                    VelocityField.SetValue(player, direction * (speed + 0.01f));
                }
                else
                {
                    VelocityField.SetValue(player, direction * (velocity.magnitude + 0.01f));
                }

                player.AddNewBuff(
                    new BuffContainer
                    {
                        id = "nefariouswucklemod_proprioceptivedrift_pillsbuff",
                        loseOverTime = true,
                        loseRate = 1f,
                        buffTime = 1f,
                        multiplier = 1f,
                        loseRateEffectedByPerks = false,
                        buffs = new List<BuffContainer.Buff>
                        {
                            new BuffContainer.Buff
                            {
                                id = "pilled",
                                maxAmount = 3f,
                                amount = 3f,
                            },
                        },
                    }
                );

                PlayDashSound(player, UtilFunctions.FindAudioClip("item_rebar_thrown"), 2f);
            }

            public static void PlayDashSound(ENT_Player? player, AudioClip? clip, float volume = 1f)
            {
                if (player == null || clip == null)
                    return;

                GameObject audioObject = new GameObject("DashSound");

                audioObject.transform.SetParent(player.transform, false);
                audioObject.transform.localPosition = Vector3.zero;

                AudioSource source = audioObject.AddComponent<AudioSource>();

                source.clip = clip;
                source.volume = volume;
                source.spatialBlend = 1f;
                source.Play();

                UnityEngine.Object.Destroy(audioObject, clip.length + 0.1f);
            }
        }

        public class ProprioceptiveDriftJumpModule : CustomDoubleJumpModule
        {
            public override bool ConsumeDoubleJump(out bool overrideForce)
            {
                bool success = base.ConsumeDoubleJump(out overrideForce);

                if (!success)
                    return false;

                return true;
            }
        }

        [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.Jump))]
        public static class ProprioceptiveDriftJumpPatch
        {
            private static readonly FieldInfo ExtraJumpsField = AccessTools.Field(
                typeof(ENT_Player),
                "extraJumpsRemaining"
            );

            private static readonly FieldInfo TemporaryExtraJumpsField = AccessTools.Field(
                typeof(ENT_Player),
                "temporaryExtraJumpsRemaining"
            );
            private static readonly FieldInfo VelocityField = AccessTools.Field(
                typeof(ENT_Player),
                "vel"
            );

            [HarmonyPrefix]
            public static void Prefix(ENT_Player __instance, out int __state)
            {
                Vector3 velocity = (Vector3)VelocityField.GetValue(__instance);

                JumpDetectionFunction.BeginJump(__instance, velocity);

                __state =
                    (int)ExtraJumpsField.GetValue(__instance)
                    + (int)TemporaryExtraJumpsField.GetValue(__instance);
            }

            [HarmonyPostfix]
            public static void Postfix(ENT_Player __instance, int __state)
            {
                int remaining =
                    (int)ExtraJumpsField.GetValue(__instance)
                    + (int)TemporaryExtraJumpsField.GetValue(__instance);

                JumpDetectionFunction.FinishJump(__instance, remaining < __state);
            }
        }
    }
}
