using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Bindings
{
    public static class Fragility
    {
        private static BindingDefinition? instance;

        public static BindingDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Osteoporosis";
            perk.id = "nefariouswucklemod_fragility_binding";
            perk.description = """
                (-) Reduces maximum stamina by <color=#ED4040>{osteo_max%}%</color>.
                (-) Reduces stamina regeneration by <color=#ED4040>{osteo_regen%}%</color>.
                (-) Reduces stamina gained from other sources by <color=#ED4040>{osteo_gain%}%</color>.
                (-) Sprinting drains <color=#ED4040>{osteo_sprint}</color> stamina per second.
                """;
            perk.flavorText = "Get a grip.";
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

            PerkModule_ItemAdder medsAdder = new PerkModule_ItemAdder
            {
                itemsToAdd = new List<Item_Object>(),
            };

            Debug.Log("[NefariousWuckleMod] Searching for item_pillbottle");

            Item_Object pill = CL_AssetManager.GetItemObjectPrefab("item_pillbottle");

            Debug.Log("[NefariousWuckleMod] Result: " + (pill == null ? "NULL" : pill.name));

            if (pill != null)
            {
                Debug.Log("[NefariousWuckleMod] Found PillBottle!");

                medsAdder.itemsToAdd.Add(pill);
                medsAdder.itemsToAdd.Add(pill);
            }
            else
            {
                Debug.LogError(
                    "[NefariousWuckleMod] PillBottle not found! "
                        + "Asset manager may not be initialized."
                );
            }

            perk.modules = new List<PerkModule> { medsAdder, new FragilityDescriptionModule() };

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T3_Bulletproof", perk);

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_fragility_binding_buff",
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
                        maxAmount = -0.3f,
                        amount = -0.3f,
                    },
                },
            };

            instance = new BindingDefinition(perk, scoreMultiplierBonus: 1f, scoreBonus: 0f);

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

                if (__instance.HasPerk("nefariouswucklemod_fragility_binding"))
                {
                    amount *=
                        0.5f
                        * (
                            1f
                            / __instance
                                .GetPerk("nefariouswucklemod_fragility_binding")
                                .GetStackEvaluationMultiplier()
                        );
                }
            }
        }

        [HarmonyPatch(typeof(ENT_Player), "HandStamina")]
        public static class FragilitySprintPatch
        {
            [HarmonyPostfix]
            public static void Postfix(ENT_Player __instance, int hand)
            {
                if (!__instance.HasPerk("nefariouswucklemod_fragility_binding"))
                    return;

                if (!__instance.IsSprinting())
                    return;

                Perk osteoporosis = __instance.GetPerk("nefariouswucklemod_fragility_binding");

                float multiplier = osteoporosis.GetStackEvaluationMultiplier();

                __instance.hands[hand].DamageGripStrength(Time.deltaTime * 1.5f * multiplier);
            }
        }

        [System.Serializable]
        private class FragilityDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (
                    key != "osteo_max"
                    && key != "osteo_regen"
                    && key != "osteo_gain"
                    && key != "osteo_sprint"
                )
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_fragility_binding");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                switch (key)
                {
                    case "osteo_max":
                        return 0.25f * multiplier;

                    case "osteo_regen":
                        return 0.30f * multiplier;

                    case "osteo_gain":
                        return 1f - (0.5f / multiplier);

                    case "osteo_sprint":
                        return 1.5f * multiplier;

                    default:
                        return float.NaN;
                }
            }
        }
    }
}
