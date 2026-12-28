using System.Collections.Generic;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Experimentals
{
    public static class PolarityShift
    {
        private static ExperimentalDefinition? instance;
        private const float PShiftJumpDebuff = -0.4f;

        public static ExperimentalDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();

            perk.title = "Gravitropic Vestibulopathy";
            perk.id = "nefariouswucklemod_polarityshift_experimental";

            perk.description = """
                (+)Press Jump to invert gravity.
                (+)Double jumps grant additional charge.
                <color=#ED4040>(-){pshift_jump%}% reduced jump height.</color>
                <color=#ED4040>(-)Fall damage is applied when falling upwards.</color>
                <color=#ED4040>(-)Falling upwards drains stamina.</color>
                <color=#ED4040>(-)No jumping while you have charge.</color>
                """;

            perk.flavorText =
                "WARNING: Repeated gravitational inversion may cause disorientation, nausea, and an inability to distinguish falling from flying.";

            perk.perkType = Perk.PerkType.delta;
            perk.canStack = false;
            perk.stackMax = 1;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 1f);

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_polarityshift_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "reduceFallDamageDistance",
                        maxAmount = 1f,
                        amount = 1f,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addJump",
                        maxAmount = PShiftJumpDebuff,
                        amount = PShiftJumpDebuff,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addAirControl",
                        maxAmount = 0.25f,
                        amount = 0.25f,
                    },
                },
            };

            perk.modules = new List<PerkModule>
            {
                new PolarityShiftPerkModule(),
                new PolarityShiftDescriptionModule(),
            };
            PerkDefinition.FetchVanillaPerkAssets("Perk_MetabolicStasis", perk);

            perk.tags.Add("unstable-mixed");

            instance = new ExperimentalDefinition(perk);
            return instance;
        }

        [Serializable]
        public class PolarityShiftDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "pshift_jump")
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_streamlining_perk");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                return -PShiftJumpDebuff * multiplier;
            }
        }

        public static class GravityState
        {
            private static int suppressJumpFrame = -1;
            public static ENT_Player? ActivePlayer { get; private set; }

            public static bool IsActive(ENT_Player player)
            {
                return ActivePlayer == player;
            }

            public static void Activate(ENT_Player player)
            {
                ActivePlayer = player;
            }

            public static void Deactivate(ENT_Player player, bool suppressJump = false)
            {
                if (ActivePlayer != player)
                    return;

                ActivePlayer = null;

                if (suppressJump)
                    suppressJumpFrame = Time.frameCount;
            }

            public static bool ShouldBlockJump(ENT_Player player)
            {
                return IsActive(player) || suppressJumpFrame == Time.frameCount;
            }
        }

        public class PolarityShiftPerkModule : PerkModule
        {
            private const float BaseMaxCharge = 10f;
            private const float RechargeRate = 0.5f;
            private const float CooldownDuration = 25f;

            private float chargeTime;
            private float cooldownTime;

            private ENT_Player? player;
            private Perk? perk;
            private static PolarityShiftPerkModule? currentModule;

            private static readonly AccessTools.FieldRef<ENT_Player, int> TemporaryJumps =
                AccessTools.FieldRefAccess<ENT_Player, int>("temporaryExtraJumpsRemaining");

            public static bool HasCharge =>
                currentModule != null
                && currentModule.chargeTime > 0f
                && currentModule.cooldownTime <= 0f;

            private float GetMaxCharge()
            {
                if (player == null)
                    return BaseMaxCharge;

                int permanentJumps = player.extraJumps;
                int buffJumps = Mathf.Max(
                    0,
                    Mathf.CeilToInt(player.curBuffs.GetBuff("addExtraJumps"))
                );
                int perkJumps = GetPerkDoubleJumpCount();
                int temporaryJumps = TemporaryJumps(player);

                int totalPermanentJumps = permanentJumps + buffJumps + perkJumps;

                float bonus = totalPermanentJumps * 0.25f + temporaryJumps * 0.05f;

                return BaseMaxCharge * (1f + bonus);
            }

            private int GetPerkDoubleJumpCount()
            {
                if (player == null || player.perks == null)
                    return 0;

                int jumps = 0;

                foreach (Perk ownedPerk in player.perks)
                {
                    if (ownedPerk == null || ownedPerk.modules == null)
                        continue;

                    foreach (PerkModule module in ownedPerk.modules)
                    {
                        if (module is PerkModule_DoubleJump doubleJump)
                        {
                            jumps += doubleJump.jumpsPerStack * ownedPerk.GetStackAmount();
                        }
                    }
                }

                return jumps;
            }

            private Color GetChargeColor()
            {
                float maxCharge = GetMaxCharge();

                float percentage = maxCharge > 0f ? Mathf.Clamp01(chargeTime / maxCharge) : 0f;

                if (percentage >= 0.5f)
                {
                    // White -> Blue
                    return Color.Lerp(Color.white, Color.blue, (percentage - 0.5f) * 2f);
                }

                // Red -> White
                return Color.Lerp(Color.red, Color.white, percentage * 2f);
            }

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);

                player = ENT_Player.GetPlayer();
                perk = p;

                chargeTime = GetMaxCharge();
                cooldownTime = 0f;

                perk.SetBarValue(1f);

                currentModule = this;
            }

            public override void Update()
            {
                base.Update();

                if (player == null)
                    return;

                float maxCharge = GetMaxCharge();
                chargeTime = Mathf.Min(chargeTime, maxCharge);

                if (!player.HasPerk("nefariouswucklemod_polarityshift_experimental"))
                {
                    GravityState.Deactivate(player);
                    chargeTime = maxCharge;
                    cooldownTime = 0f;
                    return;
                }

                if (GravityState.IsActive(player))
                {
                    if (InputManager.GetButton("Jump").Down)
                    {
                        GravityState.Deactivate(player, suppressJump: true);
                        player.RemoveBuff("nefariouswucklemod_polarityshift_pillsbuff");
                        player.AddNewBuff(
                            new BuffContainer
                            {
                                id = "nefariouswucklemod_polarityshift_roidedbuff",
                                loseOverTime = true,
                                loseRate = 0.5f,
                                buffTime = 1f,
                                multiplier = 1f,
                                loseRateEffectedByPerks = false,
                                buffs = new List<BuffContainer.Buff>
                                {
                                    new BuffContainer.Buff
                                    {
                                        id = "roided",
                                        maxAmount = 3f,
                                        amount = 3f,
                                    },
                                },
                            }
                        );

                        AudioManager.PlaySound(
                            UtilFunctions.FindAudioClip("item_artifact_EVA_glove_deactivate"),
                            player.transform,
                            0.5f
                        );

                        Debug.Log("[NefariousWuckleMod] [Polarity Shift] Gravity disabled.");

                        return;
                    }

                    chargeTime -= Time.deltaTime;
                    foreach (ENT_Player.Hand hand in player.hands)
                    {
                        float gripStrength = hand.GetGripStrength();

                        if (gripStrength <= 0.1f)
                            continue;

                        float drain = 1.5f * Time.deltaTime;

                        drain = Mathf.Min(drain, gripStrength - 0.1f);

                        hand.DamageGripStrength(drain);
                    }

                    if (perk != null)
                        perk.SetBarValue(0f);

                    if (chargeTime <= 0f)
                    {
                        chargeTime = 0f;

                        GravityState.Deactivate(player);
                        cooldownTime = CooldownDuration;
                        player.RemoveBuff("nefariouswucklemod_polarityshift_pillsbuff");
                        player.AddNewBuff(
                            new BuffContainer
                            {
                                id = "nefariouswucklemod_polarityshift_roidedbuff",
                                loseOverTime = true,
                                loseRate = 0.5f,
                                buffTime = 1f,
                                multiplier = 1f,
                                loseRateEffectedByPerks = false,
                                buffs = new List<BuffContainer.Buff>
                                {
                                    new BuffContainer.Buff
                                    {
                                        id = "roided",
                                        maxAmount = 3f,
                                        amount = 3f,
                                    },
                                },
                            }
                        );

                        AudioManager.PlaySound(
                            UtilFunctions.FindAudioClip("item_artifact_EVA_glove_deactivate"),
                            player.transform,
                            0.5f
                        );

                        Debug.Log(
                            "[NefariousWuckleMod] [Polarity Shift] Charge exhausted. Cooldown started."
                        );
                    }

                    return;
                }

                if (cooldownTime > 0f)
                {
                    cooldownTime -= Time.deltaTime;

                    if (perk != null)
                    {
                        perk.SetBarValue(1f - Mathf.Clamp01(cooldownTime / CooldownDuration));
                    }

                    if (cooldownTime <= 0f)
                    {
                        cooldownTime = 0f;
                        chargeTime = maxCharge;

                        AudioManager.PlaySound(
                            UtilFunctions.FindAudioClip("double_jump_recharge"),
                            player.transform.position,
                            0.5f
                        );

                        Debug.Log("[NefariousWuckleMod] [Polarity Shift] Fully recharged.");

                        if (perk != null)
                            perk.SetBarValue(1f);
                    }

                    return;
                }

                chargeTime = Mathf.Min(chargeTime + RechargeRate * Time.deltaTime, maxCharge);

                // if (perk != null)
                //     perk.SetBarValue(chargeTime / maxCharge);

                if (InputManager.GetButton("Jump").Down && chargeTime > 0f)
                {
                    Activate();

                    AudioManager.PlaySound(
                        UtilFunctions.FindAudioClip("item_artifact_EVA_glove_deactivate"),
                        player.transform,
                        0.5f
                    );
                    player.RemoveBuff("nefariouswucklemod_polarityshift_roidedbuff");
                    player.AddNewBuff(
                        new BuffContainer
                        {
                            id = "nefariouswucklemod_polarityshift_pillsbuff",
                            loseOverTime = true,
                            loseRate = 0.5f,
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
                }
            }

            private void Activate()
            {
                if (player == null)
                    return;

                GravityState.Activate(player);

                Debug.Log("[NefariousWuckleMod] [Polarity Shift] Gravity inverted!");
            }

            public override string GetCounterString()
            {
                if (player == null)
                    return "";

                float maxCharge = GetMaxCharge();

                if (maxCharge <= 0f)
                    return "0%";

                float percentage = Mathf.Clamp01(chargeTime / maxCharge) * 100f;

                Color color = GetChargeColor();

                string returnString =
                    $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{Mathf.CeilToInt(percentage)}%</color>";

                return PolarityShiftPerkModule.HasCharge ? returnString : "";
            }

            public override void OnDestroy(Perk p)
            {
                if (player != null)
                    GravityState.Deactivate(player);

                p.SetBarValue(1f);
                base.OnDestroy(p);

                if (currentModule == this)
                    currentModule = null;
            }
        }

        [HarmonyPatch(typeof(ENT_Player), "Movement")]
        public static class PolarityShiftGravityPatch
        {
            [HarmonyPrefix]
            public static void Prefix(ENT_Player __instance, out float __state)
            {
                __state = __instance.gravity;

                if (!GravityState.IsActive(__instance))
                    return;

                __instance.gravity = -0.5f * __state;
            }

            [HarmonyFinalizer]
            public static System.Exception? Finalizer(
                ENT_Player __instance,
                float __state,
                System.Exception? __exception
            )
            {
                __instance.gravity = __state;

                return __exception;
            }
        }

        [HarmonyPatch(typeof(ENT_Player), "FallingDamage")]
        public static class PolarityShiftFallDamagePatch
        {
            private static ENT_Player? trackedPlayer;
            private static bool rising;
            private static float riseStartHeight;
            private static float riseHurtTime;

            private static readonly AccessTools.FieldRef<ENT_Player, Vector3> CorrectedVelocity =
                AccessTools.FieldRefAccess<ENT_Player, Vector3>("correctedVelocity");

            private static readonly AccessTools.FieldRef<ENT_Player, bool> IsSwimming =
                AccessTools.FieldRefAccess<ENT_Player, bool>("isSwimming");

            private static void Reset(ENT_Player player)
            {
                if (trackedPlayer != player)
                    return;

                trackedPlayer = null;
                rising = false;
                riseStartHeight = 0f;
                riseHurtTime = 0f;
            }

            public static float GetUpwardFallDistance(ENT_Player player)
            {
                if (!rising || trackedPlayer != player)
                    return 0f;

                float height = CL_GameManager.gMan.GetPlayerCorrectedHeight();

                return Mathf.Max(height - riseStartHeight, 0f);
            }

            [HarmonyPrefix]
            public static bool Prefix(ENT_Player __instance)
            {
                if (!GravityState.IsActive(__instance))
                {
                    Reset(__instance);
                    return true;
                }

                if (
                    __instance.dead
                    || __instance.IsHanging()
                    || IsSwimming(__instance)
                    || __instance.noclip
                )
                {
                    Reset(__instance);
                    return false;
                }

                float velocity = CorrectedVelocity(__instance).y;
                float height = CL_GameManager.gMan.GetPlayerCorrectedHeight();

                if (velocity > 3f)
                {
                    if (!rising || trackedPlayer != __instance)
                    {
                        trackedPlayer = __instance;
                        riseStartHeight = height;
                        rising = true;
                        riseHurtTime = 0f;
                    }

                    float distance = Mathf.Max(height - riseStartHeight, 0f);
                    float maxDistance = __instance.GetCurrentMaxFallDistance();

                    if (distance > maxDistance)
                    {
                        if (riseHurtTime > 0f)
                        {
                            riseHurtTime -= Time.deltaTime;
                        }
                        else
                        {
                            riseHurtTime = 1f;

                            var info = Damageable.DamageInfo.CreateDamageInfo(0.1f, "falling");

                            __instance.Damage(info);
                        }

                        if (distance > maxDistance * 4f && !__instance.dead)
                        {
                            __instance.Kill("falling");
                        }
                    }
                    else
                    {
                        riseHurtTime = 0f;
                    }

                    return false;
                }

                if (rising && trackedPlayer == __instance)
                {
                    float distance = Mathf.Max(height - riseStartHeight, 0f);
                    float maxDistance = __instance.GetCurrentMaxFallDistance();

                    float damage = Mathf.Ceil((distance - (maxDistance + 10f)) / 15f) + 1f;

                    if (distance > maxDistance)
                    {
                        var tags = new List<string> { "fall-land" };

                        var info = Damageable.DamageInfo.CreateDamageInfo(damage, "falling", tags);

                        __instance.Damage(info);
                    }

                    Reset(__instance);
                }

                return false;
            }
        }

        [HarmonyPatch(typeof(Perk), nameof(Perk.CanSpawn))]
        public static class PolarityShiftGenPatch
        {
            [HarmonyPostfix]
            static void Postfix(Perk __instance, ref bool __result)
            {
                if (instance == null || __instance == null)
                    return;

                if (__instance.id != instance.Perk.id)
                    return;

                // unsure if this works
                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                {
                    Debug.Log("[NefariousWuckleMod] [PolarityShift] Can't find player");
                    return;
                }

                if (player.HasPerk("Perk_FractalImplant"))
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [PolarityShift] Fractal Implant detected. Preventing spawn."
                    );
                    __result = false;
                }
            }
        }

        [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.GetCurrentFallDistance))]
        public static class PolarityShiftFallDistancePatch
        {
            [HarmonyPostfix]
            public static void Postfix(ENT_Player __instance, ref float __result)
            {
                if (!GravityState.IsActive(__instance))
                    return;

                __result = PolarityShiftFallDamagePatch.GetUpwardFallDistance(__instance);
            }
        }

        [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.Jump))]
        public static class PolarityShiftJumpPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(ENT_Player __instance)
            {
                if (!__instance.HasPerk("nefariouswucklemod_polarityshift_experimental"))
                    return true;

                return !PolarityShiftPerkModule.HasCharge;
            }
        }
    }
}
