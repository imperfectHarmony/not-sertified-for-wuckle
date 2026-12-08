using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Bindings
{
    public static class Comboed
    {
        private static BindingDefinition? instance;

        public static BindingDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Comboed";
            perk.id = "nefariouswucklemod_tagteam_binding";
            perk.description = "Taking damage will ruin your day.";
            perk.flavorText = "Why'd you waste evasive on THAT?";
            perk.perkType = Perk.PerkType.binding;
            perk.cost = 1;
            perk.canStack = true;
            perk.stackMax = 10;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = new AnimationCurve(
                new Keyframe(0f, 0.2235f),
                new Keyframe(0.1f, 0.149f),
                new Keyframe(0.2f, 0.0894f),
                new Keyframe(0.3f, 0.0447f),
                new Keyframe(0.4f, 0.0298f),
                new Keyframe(1f, 0.0149f)
            );

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T2_PulseBladder", perk);

            instance = new BindingDefinition(perk, scoreMultiplierBonus: 0.5f, scoreBonus: 0f);

            return instance;
        }

        [HarmonyPatch(typeof(ENT_Player), "Damage")]
        public static class ComboDamagePatch
        {
            [HarmonyPrefix]
            public static void Prefix(
                ENT_Player __instance,
                out (bool, Vector3) __state,
                Damageable.DamageInfo info
            )
            {
                Debug.Log(
                    $"[NefariousWuckleMod] [TagTeam] Player Damage called! Amount: {info?.amount}, Type: {info?.type}"
                );

                if (info == null)
                {
                    __state = (false, Vector3.zero);
                    return;
                }

                bool tookDamage = info.amount > 0;

                __state = (tookDamage, info.direction);
            }

            [HarmonyPostfix]
            public static void Postfix(
                ENT_Player __instance,
                (bool tookDamage, Vector3 direction) __state
            )
            {
                if (__state.tookDamage && __instance.HasPerk("nefariouswucklemod_tagteam_binding"))
                {
                    __instance.AddNewBuff(
                        new BuffContainer
                        {
                            id = "nefariouswucklemod_tagteam_binding_yeet_buff",
                            loseOverTime = true,
                            loseRate = 0.25f,
                            buffTime = 1f,
                            multiplier = 1f,
                            loseRateEffectedByPerks = false,
                            buffs = new List<BuffContainer.Buff>
                            {
                                new BuffContainer.Buff
                                {
                                    id = "addSpeed",
                                    maxAmount = -1f,
                                    amount = -1f,
                                },
                                new BuffContainer.Buff
                                {
                                    id = "addReach",
                                    maxAmount = -1f,
                                    amount = -1f,
                                },
                                new BuffContainer.Buff
                                {
                                    id = "addAirControl",
                                    maxAmount = -0.5f,
                                    amount = -0.5f,
                                },
                                new BuffContainer.Buff
                                {
                                    id = "bloodied",
                                    maxAmount = 1f,
                                    amount = 1f,
                                },
                                new BuffContainer.Buff
                                {
                                    id = "addGravity",
                                    maxAmount = -0.25f,
                                    amount = -0.25f,
                                },
                                new BuffContainer.Buff
                                {
                                    id = "sway",
                                    maxAmount = 2.5f,
                                    amount = 2.5f,
                                },
                            },
                        }
                    );

                    Vector3 yeetDirection = -__state.direction;

                    yeetDirection.Normalize();

                    __instance.AddForce(yeetDirection, "tagteam");
                }
            }
        }
    }
}
