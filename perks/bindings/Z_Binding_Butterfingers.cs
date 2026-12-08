using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Bindings
{
    public static class Butterfingers
    {
        private static BindingDefinition? instance;
        private static readonly string[] itemBlacklist = { "Item_Hands_Hammer" };
        private static readonly HashSet<HandItem> pendingDrops = new();

        private static readonly float baseChance = NefariousPlugin.ButterfingersDropChance.Value;

        public static BindingDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Butterfingers";
            perk.id = "nefariouswucklemod_butterfingers_binding";
            perk.description = """
                Taking damage has a {butterfingers_drop%}% chance to force you to drop whatever you're holding.
                Excludes the Hammer.
                """;
            perk.flavorText = "Butterfingers?";
            perk.perkType = Perk.PerkType.binding;
            perk.cost = 1;
            perk.canStack = false;
            perk.useBuff = true;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 1f);
            perk.modules = new List<PerkModule> { new ButterfingersDescriptionModule() };

            PerkDefinition.FetchVanillaPerkAssets("Perk_MuscleRelaxants", perk);

            instance = new BindingDefinition(perk, scoreMultiplierBonus: 0.5f, scoreBonus: 0f);

            return instance;
        }

        [Serializable]
        public class ButterfingersDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "butterfingers_drop")
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_butterfingers_binding");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                return NefariousPlugin.ButterfingersDropChance.Value * multiplier;
            }
        }

        private static void DropItem(ENT_Player.Hand hand, ENT_Player player)
        {
            if (hand == null || player == null)
                return;

            var item = hand.GetHandItem();

            if (item == null)
                return;

            Vector3 dropPosition = player.transform.position + Vector3.up * 0.25f;

            bool dropped = Inventory.instance.DropItemFromHand(
                dropPosition,
                hand.id,
                addtoInventory: false,
                force: false,
                pocket: false
            );

            Debug.Log($"[NefariousWuckleMod] [Butterfingers] Drop result: {dropped}");
        }

        [HarmonyPatch(typeof(HandItem), "Update")]
        public static class PendingDropPatch
        {
            [HarmonyPostfix]
            public static void Postfix(HandItem __instance)
            {
                if (__instance == null)
                    return;

                if (!pendingDrops.Contains(__instance))
                    return;

                if (__instance.used)
                    return;

                pendingDrops.Remove(__instance);

                var hand = __instance.hand;

                if (hand == null)
                    return;

                var player = hand.GetPlayer();

                DropItem(hand, player);
            }
        }

        [HarmonyPatch(typeof(ENT_Player), "Damage")]
        public static class ButterfingersDamagePatch
        {
            [HarmonyPrefix]
            public static void Prefix(
                ENT_Player __instance,
                out bool __state,
                Damageable.DamageInfo info
            )
            {
                __state = info != null && info.amount > 0;
            }

            [HarmonyPostfix]
            public static void Postfix(ENT_Player __instance, bool __state)
            {
                if (__instance == null || !__state)
                    return;

                if (!__instance.HasPerk("nefariouswucklemod_butterfingers_binding"))
                    return;

                if (__instance.hands == null)
                    return;

                foreach (ENT_Player.Hand hand in __instance.hands)
                {
                    if (UnityEngine.Random.value > baseChance)
                        continue;

                    if (hand == null)
                        continue;

                    var item = hand.GetHandItem();

                    if (item == null)
                        continue;

                    Debug.Log($"[NefariousWuckleMod] [Butterfingers] Checking item {item.name}");

                    if (
                        itemBlacklist.Any(blacklisted =>
                            item.name.StartsWith(blacklisted, StringComparison.OrdinalIgnoreCase)
                        )
                    )
                        continue;

                    if (item.used)
                    {
                        Debug.Log(
                            $"[NefariousWuckleMod] [Butterfingers] "
                                + $"Item {item.name} is busy. Deferring drop."
                        );

                        pendingDrops.Add(item);
                        continue;
                    }

                    DropItem(hand, __instance);
                }
            }
        }
    }
}
