using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Experimentals
{
    public static class DejaVu
    {
        private static ExperimentalDefinition? instance;
        private static readonly float baseChance = NefariousPlugin.DejaVuBaseChance.Value;

        public static ExperimentalDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Deja Vu";
            perk.id = "nefariouswucklemod_dejavu_experimental";
            perk.description = """
                (+)When consuming some items, there is a {dejavu_chance%}% chance for a duplicate to be added to your inventory.
                <color=#ED4040>(-)Inventory capacity is slightly reduced.</color>
                <color=#ED4040>(-)Does not work on Grubs. You monster.</color>
                """;
            perk.flavorText = """
                Side effects of memetic cross-contamination may include hallucinations, paranoia, delusion and/or fatal hemmorhaging. 
                If you experience any of these symptoms, please inform your local Superstructure supervisor and seek medical attention immediately.
                """;
            perk.perkType = Perk.PerkType.unstable;
            perk.canStack = true;
            perk.stackMax = 3;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 0.5f);
            perk.modules = new List<PerkModule> { new DejaVuDescriptionModule() };

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T1_EmployeeRetention", perk);

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_dejavu_capacity_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "addCapacity",
                        maxAmount = -2f,
                        amount = -2f,
                    },
                },
            };

            perk.tags.Add("unstable-mixed");

            instance = new ExperimentalDefinition(perk);
            return instance;
        }

        private static float GetChance(Perk perk)
        {
            return Mathf.Clamp01(baseChance * perk.GetStackEvaluationMultiplier());
        }

        private static bool ShouldDuplicate(ENT_Player player)
        {
            if (instance == null)
                return false;

            Perk ownedPerk = player.GetPerk(instance.Perk.id);

            if (ownedPerk == null)
                return false;

            return UnityEngine.Random.value < GetChance(ownedPerk);
        }

        [HarmonyPatch(typeof(HandItem_Food), "Eat")]
        public class DejaVuFoodPatch()
        {
            [HarmonyPrefix]
            public static void Prefix(
                HandItem_Food __instance,
                out (Item? clone, bool active) __state
            )
            {
                ENT_Player player = __instance.hand.GetPlayer();

                bool duplicate = ShouldDuplicate(player);

                __state = (duplicate ? __instance.item.GetClone() : null, duplicate);
            }

            [HarmonyPostfix]
            public static void Postfix(HandItem_Food __instance, (Item? clone, bool active) __state)
            {
                if (!__state.active)
                    return;

                if (__state.clone == null)
                    return;

                ENT_Player player = __instance.hand.GetPlayer();

                Inventory.instance.AddItemToInventoryScreen(
                    new Vector3(0f, 0f, 1f),
                    __state.clone,
                    localSpacePosition: true,
                    pushItems: true
                );
            }
        }

        [HarmonyPatch(typeof(HandItem_Buff), "StartBuff")]
        public class DejaVuBuffPatch()
        {
            [HarmonyPrefix]
            public static void Prefix(
                HandItem_Buff __instance,
                out (Item? clone, bool active) __state
            )
            {
                if (__instance is HandItem_Buff_Grub)
                {
                    __state = (null, false);
                    return;
                }

                ENT_Player player = __instance.hand.GetPlayer();

                bool duplicate = ShouldDuplicate(player);

                __state = (duplicate ? __instance.item.GetClone() : null, duplicate);
            }

            [HarmonyPostfix]
            public static void Postfix(HandItem_Buff __instance, (Item? clone, bool active) __state)
            {
                if (!__state.active)
                    return;

                if (__state.clone == null)
                    return;

                Inventory.instance.AddItemToInventoryScreen(
                    new Vector3(0f, 0f, 1f),
                    __state.clone,
                    localSpacePosition: true,
                    pushItems: true
                );
            }
        }

        [HarmonyPatch(typeof(HandItem_BlinkEye), "StopUse")]
        public class DejaVuEyePatch
        {
            private static readonly FieldInfo HoldTimeField = AccessTools.Field(
                typeof(HandItem_BlinkEye),
                "holdTime"
            )!;

            private static readonly FieldInfo QuickTimeField = AccessTools.Field(
                typeof(HandItem_BlinkEye),
                "quickTime"
            )!;

            [HarmonyPrefix]
            public static void Prefix(
                HandItem_BlinkEye __instance,
                out (
                    Item? clone,
                    int uses,
                    bool active,
                    bool wasUsed,
                    float holdTime,
                    float quickTime
                ) __state
            )
            {
                ENT_Player player = __instance.hand.GetPlayer();

                bool duplicate = ShouldDuplicate(player);

                __state = (
                    duplicate ? __instance.item.GetClone() : null,
                    int.TryParse(__instance.item.GetFirstDataStringByType("uses"), out int uses)
                        ? uses
                        : 0,
                    duplicate,
                    __instance.used,
                    (float)HoldTimeField.GetValue(__instance)!,
                    (float)QuickTimeField.GetValue(__instance)!
                );
            }

            [HarmonyPostfix]
            public static void Postfix(
                HandItem_BlinkEye __instance,
                (
                    Item? clone,
                    int uses,
                    bool active,
                    bool wasUsed,
                    float holdTime,
                    float quickTime
                ) __state
            )
            {
                if (!__state.active || !__state.wasUsed)
                    return;

                if (__state.holdTime < 0.2f && __state.quickTime <= 0f)
                    return;

                ENT_Player player = __instance.hand.GetPlayer();

                if (__state.uses != 1 || !__instance.crushOnLastUse || player.HasInfiniteAmmo())
                    return;

                Item newEye = __state.clone!;

                newEye.SetFirstDataStringsofType("uses", "3");

                Inventory.instance.AddItemToInventoryScreen(
                    new Vector3(0f, 0f, 1f),
                    newEye,
                    localSpacePosition: true,
                    pushItems: true
                );
            }
        }

        [System.Serializable]
        public class DejaVuDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "dejavu_chance")
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_dejavu_experimental");

                if (perk == null)
                    return baseChance;

                float multiplier = total
                    ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                return Mathf.Clamp01(baseChance * multiplier);
            }
        }
    }
}
