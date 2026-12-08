using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Standards
{
    public static class Dividends
    {
        private static PerkDefinition? instance;
        private static readonly float baseChance = NefariousPlugin.DividendsBaseChance.Value;

        public static PerkDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Dividends";
            perk.id = "nefariouswucklemod_dividends_perk";
            perk.description = """
                (+) Upon revival by disk, gain roaches equal to {dividends_percent%}% of the value of lost items.
                (+) Refunds {dividends_percent%}% of roaches spent when purchasing items from vending machines.
                (+) Additional stacks increase the proportion of value refunded.
                """;
            // perk.description = """
            // (+) Additional stacks increase the proportion of value refunded.
            // """;
            perk.flavorText = "Company insurance policies are pricey, but worth it.";
            perk.perkType = Perk.PerkType.standard;
            perk.canStack = true;
            perk.stackMax = 3;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 0.3f);
            perk.useBuff = false;
            perk.modules = new List<PerkModule> { new DividendsDescriptionModule() };
            perk.cost = 10;

            PerkDefinition.FetchVanillaPerkAssets("Perk_DeepPockets", perk);

            instance = new PerkDefinition(perk);
            return instance;
        }

        private static float GetDividendPercent(Perk perk)
        {
            return baseChance * perk.GetStackEvaluationMultiplier();
        }

        private class ItemSnapshot
        {
            public string prefabName;
            public int worth;

            public ItemSnapshot(Item item)
            {
                prefabName = item.prefabName;
                worth = item.worth;
            }
        }

        private static void AddSnapshot(List<ItemSnapshot> result, Item item)
        {
            if (item != null)
                result.Add(new ItemSnapshot(item));
        }

        private static List<ItemSnapshot> SnapshotSaveData(ENT_Player.SaveData data)
        {
            List<ItemSnapshot> result = new();

            if (data == null)
                return result;

            if (data.inventory != null)
            {
                foreach (Item item in data.inventory)
                    AddSnapshot(result, item);
            }

            if (data.handInventory != null)
            {
                foreach (Item item in data.handInventory)
                    AddSnapshot(result, item);
            }

            AddPouchSnapshots(result, data.pouchInventory);
            AddPouchSnapshots(result, data.pocketInventory);

            return result;
        }

        private static void AddPouchSnapshots(
            List<ItemSnapshot> result,
            Inventory.Pouch.PouchSaveData[] pouches
        )
        {
            if (pouches == null)
                return;

            foreach (var pouch in pouches)
            {
                if (pouch.items == null)
                    continue;

                foreach (Item item in pouch.items)
                    AddSnapshot(result, item);
            }
        }

        private static List<ItemSnapshot> SnapshotCurrentInventory(ENT_Player player)
        {
            List<ItemSnapshot> result = new();

            if (player == null || Inventory.instance == null)
                return result;

            Inventory inventory = Inventory.instance;

            if (inventory.bagItems != null)
            {
                foreach (Item item in inventory.bagItems)
                {
                    if (item == null)
                        continue;

                    bool inPouch = false;

                    foreach (var pouch in inventory.GetAllPouches())
                    {
                        if (pouch.pouchItems.Contains(item))
                        {
                            inPouch = true;
                            break;
                        }
                    }

                    if (!inPouch)
                        AddSnapshot(result, item);
                }
            }

            foreach (var hand in inventory.itemHands)
            {
                if (hand != null)
                    AddSnapshot(result, hand.currentItem);
            }

            foreach (var pouch in inventory.GetAllPouches())
            {
                if (pouch.pouchItems == null)
                    continue;

                foreach (Item item in pouch.pouchItems)
                    AddSnapshot(result, item);
            }

            return result;
        }

        private static int CalculateCompensation(
            List<ItemSnapshot> before,
            List<ItemSnapshot> after,
            int stacks
        )
        {
            float compensationPercent = GetDividendPercent(
                ENT_Player.GetPlayer().GetPerk("nefariouswucklemod_dividends_perk")
            );

            bool[] matched = new bool[after.Count];

            int total = 0;

            foreach (ItemSnapshot original in before)
            {
                bool found = false;

                for (int i = 0; i < after.Count; i++)
                {
                    if (matched[i])
                        continue;

                    if (after[i].prefabName == original.prefabName)
                    {
                        matched[i] = true;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    int compensation = Mathf.FloorToInt(original.worth * compensationPercent);

                    total += Mathf.Max(0, compensation);
                }
            }

            return total;
        }

        private static void AwardCompensation(List<ItemSnapshot> before, int stacks)
        {
            ENT_Player player = ENT_Player.GetPlayer();

            if (player == null)
                return;

            List<ItemSnapshot> after = SnapshotCurrentInventory(player);

            int compensation = CalculateCompensation(before, after, stacks);

            if (compensation <= 0)
                return;

            CL_GameManager.AddRoaches(compensation);

            Debug.Log(
                "[NefariousWuckleMod] [Dividends] Awarded "
                    + compensation
                    + " compensation roaches."
            );
        }

        private static IEnumerator AwardAfterLoad(
            IEnumerator original,
            List<ItemSnapshot> before,
            int stacks
        )
        {
            try
            {
                while (original.MoveNext())
                    yield return original.Current;
            }
            finally
            {
                (original as IDisposable)?.Dispose();
            }

            AwardCompensation(before, stacks);
        }

        [HarmonyPatch(typeof(CL_SaveManager.SaveState), nameof(CL_SaveManager.SaveState.LoadSave))]
        private static class LoadSavePatch
        {
            private static void Postfix(
                CL_SaveManager.SaveState __instance,
                object[] __args,
                ref IEnumerator __result
            )
            {
                if (__result == null)
                    return;

                if (CL_GameManager.gMan == null || !CL_GameManager.gMan.IsReviving())
                    return;

                if (__args.Length > 0 && __args[0] != null)
                    return;

                FieldInfo typeField = AccessTools.Field(typeof(CL_SaveManager.SaveState), "type");

                if (typeField == null)
                    return;

                object saveType = typeField.GetValue(__instance);

                if (saveType == null || saveType.ToString() != "disk")
                    return;

                FieldInfo dataField = AccessTools.Field(
                    typeof(CL_SaveManager.SaveState),
                    "playerData"
                );

                if (dataField == null)
                    return;

                ENT_Player.SaveData? saveData =
                    dataField.GetValue(__instance) as ENT_Player.SaveData;

                if (saveData == null)
                    return;

                if (!saveData.HasPerk("nefariouswucklemod_dividends_perk"))
                    return;

                List<ItemSnapshot> before = SnapshotSaveData(saveData);

                ENT_Player player = ENT_Player.GetPlayer();

                if (player == null)
                    return;

                Perk dividends = player.GetPerk("nefariouswucklemod_dividends_perk");

                if (dividends == null)
                    return;

                int stacks = dividends.GetStackAmount();

                __result = AwardAfterLoad(__result, before, stacks);
            }
        }

        [HarmonyPatch(typeof(Perk), nameof(Perk.CanSpawn))]
        public static class DividendsGenPatch
        {
            [HarmonyPostfix]
            static void Postfix(Perk __instance, ref bool __result)
            {
                if (instance == null || __instance == null)
                    return;

                if (__instance.id != instance.Perk.id)
                    return;

                FieldInfo field = typeof(Perk).GetField(
                    "player",
                    BindingFlags.Instance | BindingFlags.NonPublic
                );

                // unsure if this works
                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                {
                    Debug.Log("[NefariousWuckleMod] Can't find player");
                    return;
                }

                if (CL_GameManager.GetBaseGamemode().HasActiveSetting("unlimited"))
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [Dividends] Endless roaches enabled. Preventing spawn."
                    );
                    __result = false;
                }
            }
        }

        [HarmonyPatch(
            typeof(ENV_VendingMachine),
            nameof(ENV_VendingMachine.Buy),
            new Type[] { typeof(int), typeof(bool), typeof(bool) }
        )]
        private static class VendingMachineBuyPatch
        {
            private static void Prefix(int i, bool force, bool free, out int __state)
            {
                __state = CL_GameManager.GetRoaches();
            }

            private static void Postfix(int i, bool force, bool free, int __state)
            {
                Debug.Log("[NefariousWuckleMod] Starting refund check...");

                if (force || free)
                    return;

                int currentRoaches = CL_GameManager.GetRoaches();
                int spent = __state - currentRoaches;

                if (spent <= 0)
                    return;

                ENT_Player player = ENT_Player.GetPlayer();

                if (player == null)
                    return;

                Perk dividends = player.GetPerk("nefariouswucklemod_dividends_perk");

                if (dividends == null)
                    return;

                int stacks = dividends.GetStackAmount();

                if (stacks <= 0)
                    return;

                float refundPercent = GetDividendPercent(dividends);

                int refund = Mathf.FloorToInt(spent * refundPercent);

                if (refund <= 0)
                    return;

                CL_GameManager.AddRoaches(refund);

                Debug.Log(
                    "[NefariousWuckleMod] [Dividends] Refunded "
                        + refund
                        + " roaches from vending machine purchase ("
                        + stacks
                        + " stacks)."
                );
            }
        }

        [Serializable]
        private class DividendsDescriptionModule : PerkModule
        {
            private Perk? parentPerk;

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);
                parentPerk = p;
            }

            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "dividends_percent")
                    return float.NaN;

                if (parentPerk == null)
                    return baseChance;

                float multiplier = total
                    ? parentPerk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(parentPerk);

                return baseChance * multiplier;
            }
        }
    }
}
