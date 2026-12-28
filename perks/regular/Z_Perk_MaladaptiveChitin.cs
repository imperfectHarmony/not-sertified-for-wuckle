using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Standards
{
    public static class MaladaptiveChitin
    {
        private static PerkDefinition? instance;

        public static PerkDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Hormetic Alloreactivity";
            perk.id = "nefariouswucklemod_maladaptivechitin_perk";
            perk.description = """
                (+)+{chitin_dr%}% damage reduction.
                (+)Health regeneration starts immediately after being hit.
                (+)Deal retaliatory damage to entities that attack you.
                """;
            perk.flavorText =
                "REMINDER: Do not attempt to remove, modify, or otherwise interfere with developed tissue.";
            perk.perkType = Perk.PerkType.standard;
            perk.canStack = true;
            perk.stackMax = 3;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 1f);
            perk.useBuff = true;
            perk.modules = new List<PerkModule>
            {
                new ChitinDescriptionModule(),
                new ChitinHealingModule(),
            };

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_maladaptivechitin_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "damageResist",
                        maxAmount = 0.10f,
                        amount = 0.10f,
                    },
                },
            };

            perk.cost = 0;

            PerkDefinition.FetchVanillaPerkAssets("Perk_AdrenalinePumps", perk);

            instance = new PerkDefinition(perk);
            return instance;
        }

        [System.Serializable]
        public class ChitinDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "chitin_dr")
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_maladaptivechitin_perk");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                switch (key)
                {
                    case "chitin_dr":
                        return 0.10f * multiplier;
                    default:
                        return float.NaN;
                }
            }
        }

        [System.Serializable]
        public class ChitinHealingModule : PerkModule
        {
            private ENT_Player? player;
            private float baseHealDelay = 0.5f;

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);

                player = AccessTools.Field(typeof(Perk), "player").GetValue(p) as ENT_Player;

                if (player != null)
                {
                    baseHealDelay = player.healDelay;
                }
            }

            public override void Update()
            {
                if (player != null && player.healDelay != 0f)
                {
                    player.healDelay = 0f;
                }
            }

            public override void OnDestroy(Perk p)
            {
                if (player != null)
                {
                    player.healDelay = baseHealDelay;
                }
            }
        }

        [HarmonyPatch(typeof(ENT_Player), "Damage")]
        public static class ChitinDamagePatch
        {
            [HarmonyPrefix]
            public static void Prefix(
                ENT_Player __instance,
                out bool __state,
                Damageable.DamageInfo info
            )
            {
                Debug.Log(
                    $"[NefariousWuckleMod] [MalChitin] __instance: {(__instance == null ? null : __instance.name)}"
                );

                __state = false;

                if (__instance == null || info == null)
                    return;

                Perk? perk = __instance.GetPerk("nefariouswucklemod_maladaptivechitin_perk");

                Debug.Log(
                    $"[NefariousWuckleMod] [MalChitin] Perk found: {perk != null}, Damage: {info.amount}"
                );

                if (perk == null)
                    return;

                __state = info.amount > 0;

                Debug.Log("[NefariousWuckleMod] [MalChitin] Detected damage");
            }

            [HarmonyPostfix]
            public static void Postfix(
                ENT_Player __instance,
                bool __state,
                Damageable.DamageInfo info
            )
            {
                Debug.Log(
                    $"[NefariousWuckleMod] [MalChitin] POSTFIX CALLED! "
                        + $"State: {__state}, "
                        + $"Instance: {__instance?.name}, "
                        + $"Info: {info != null}, "
                        + $"Amount: {info?.amount}"
                );

                if (!__state)
                {
                    Debug.Log("[NefariousWuckleMod] [MalChitin] Exited: __state is false");
                    return;
                }

                if (__instance == null)
                {
                    Debug.Log("[NefariousWuckleMod] [MalChitin] Exited: instance is null");
                    return;
                }

                if (info == null)
                {
                    Debug.Log("[NefariousWuckleMod] [MalChitin] Exited: info is null");
                    return;
                }

                foreach (string tag in info.tags)
                {
                    Debug.Log($"{tag}");
                }

                if (info.HasTag("chitin"))
                {
                    Debug.Log("[NefariousWuckleMod] [MalChitin] Exited: already has chitin tag");
                    return;
                }

                if (info.sourceEntity == null)
                {
                    Debug.Log("[NefariousWuckleMod] [MalChitin] Exited: sourceEntity is null");
                    return;
                }

                if (info.sourceEntity == __instance)
                {
                    Debug.Log("[NefariousWuckleMod] [MalChitin] Exited: source is self");
                    return;
                }

                Debug.Log("[NefariousWuckleMod] [MalChitin] Passed all checks!");

                if (!info.sourceEntity.dead && info.sourceEntity.damageable)
                {
                    info.sourceEntity.Damage(
                        Damageable.DamageInfo.CreateDamageInfo(
                            info.amount
                                * 0.5f
                                * __instance
                                    .GetPerk("nefariouswucklemod_maladaptivechitin_perk")
                                    .GetStackEvaluationMultiplier(),
                            "chitin"
                        )
                    );
                }
            }
        }
    }
}
