using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Bindings
{
    public static class FragilityAwful
    {
        private static BindingDefinition? instance;

        public static BindingDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Osteoporosis (Unnerfed)";
            perk.id = "nefariouswucklemod_fragilityawful_binding";
            perk.description = """
                Maximum stamina reduced. 
                All sources of stamina gain and regeneration are MASSIVELY reduced. 
                Sprinting consumes stamina.
                """;
            perk.flavorText = "Truly awful.";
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

            perk.modules = new List<PerkModule>();

            var vanillaDatabase = CL_AssetManager.GetFullCombinedAssetDatabase();

            // Debug.Log(
            //     "[NefariousWuckleMod] Combined database: " +
            //     (vanillaDatabase != null)
            // );

            // Debug.Log(
            //     "[NefariousWuckleMod] Vanilla perk count: " +
            //     (vanillaDatabase?.perkAssets?.Count ?? -1)
            // );

            // foreach (Perk p in vanillaDatabase.perkAssets)
            // {
            //     if (p != null)
            //     {
            //         Debug.Log(
            //             "[NefariousWuckleMod] Vanilla perk: " +
            //             p.title + " | " + p.id
            //         );
            //     }
            // }

            if (vanillaDatabase != null && vanillaDatabase.perkAssets != null)
            {
                // foreach (Perk p in vanillaDatabase.perkAssets)
                // {
                //     if (p != null)
                //     {
                //         Debug.Log(
                //             "[NefariousWuckleMod] Vanilla perk: " +
                //             p.title + " | " + p.id
                //         );
                //     }
                // }

                Perk skeletonPerk = vanillaDatabase.perkAssets.FirstOrDefault(p =>
                    p != null && p.id == "Perk_U_T3_Bulletproof"
                );

                if (skeletonPerk != null)
                {
                    perk.icon = skeletonPerk.icon;
                    // Debug.Log("[NefariousWuckleMod] Borrowed skeleton icon!");
                }
                else
                {
                    // Debug.LogWarning("[NefariousWuckleMod] Skeleton perk not found!");
                }
            }

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_fragilityawful_binding_buff",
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
                        maxAmount = -0.25f,
                        amount = -0.25f,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addStaminaRegen",
                        maxAmount = -0.75f,
                        amount = -0.75f,
                    },
                },
            };

            instance = new BindingDefinition(perk, scoreMultiplierBonus: 1.5f, scoreBonus: 0f);

            return instance;
        }

        [HarmonyPatch(typeof(ENT_Player), "AddGripStrength")]
        public static class FragilityGripPatch
        {
            [HarmonyPrefix]
            public static void Prefix(ENT_Player __instance, ref float amount)
            {
                if (__instance == null)
                    return;

                if (__instance.HasPerk("nefariouswucklemod_fragilityawful_binding"))
                {
                    amount *=
                        0.75f
                        * (
                            1f
                            / __instance
                                .GetPerk("nefariouswucklemod_fragilityawful_binding")
                                .GetStackEvaluationMultiplier()
                        );
                }
            }
        }

        [HarmonyPatch(typeof(ENT_Player), "HandStamina")]
        public static class FragilityAwfulSprintPatch
        {
            [HarmonyPostfix]
            public static void Postfix(ENT_Player __instance, int hand)
            {
                if (!__instance.HasPerk("nefariouswucklemod_fragilityawful_binding"))
                    return;

                if (!__instance.IsSprinting())
                    return;

                __instance.hands[hand].DamageGripStrength(Time.deltaTime * 1f);
            }
        }
    }
}
