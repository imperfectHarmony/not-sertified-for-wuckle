// using BepInEx;
// using HarmonyLib;
// using UnityEngine;
// using System.Collections.Generic;
// using System.Reflection;
// using System.Reflection.Emit;

// namespace NefariousWuckleMod.Perks.Experimentals
// {
//     public static class DejaVu_Deprecated
//     {
//         private static ExperimentalDefinition? instance;
//         public static ExperimentalDefinition Create()
//         {
//             if (instance != null)
//                 return instance;

//             Perk perk = ScriptableObject.CreateInstance<Perk>();
//             perk.title = "Deja Vu";
//             perk.id = "nefariouswucklemod_dejavu_experimental";
//             perk.description = """
//             (+) When consuming some items, this perk will be consumed to add a copy into your inventory.
//             (-) Does not work on Grubs. You monster.
//             """;
//             perk.flavorText = "Overcome by memories that do not exist.";
//             perk.perkType = Perk.PerkType.unstable;
//             //perk.cost = 1;
//             perk.canStack = true;
//             perk.stackMax = 99;
//             perk.useBuff = false;
//             perk.buffMultiplier = 1f;
//             perk.multiplierCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
//             perk.modules = new List<PerkModule>();

//             PerkDefinition.FetchVanillaPerkAssets("Perk_U_T1_EmployeeRetention", perk);

//             perk.buff = new BuffContainer
//             {
//                 id = "nefariouswucklemod_bleedingedge_experimental_buff",
//                 loseOverTime = false,
//                 loseRate = 0f,
//                 buffTime = 1f,
//                 multiplier = 1f,
//                 loseRateEffectedByPerks = false
//             };

//             instance = new ExperimentalDefinition(
//                 perk
//             );
//             return instance;
//         }

//         [HarmonyPatch(typeof(HandItem_Food), "Eat")]
//         public class DejaVuFoodPatch_Deprecated()
//         {
//             [HarmonyPrefix]
//             public static void Prefix(
//                 HandItem_Food __instance,
//                 out (Item? clone, bool active) __state
//                 )
//             {
//                 ENT_Player player = __instance.hand.GetPlayer();

//                 bool hasPerk = player.HasPerk(
//                     "nefariouswucklemod_dejavu_experimental"
//                 );

//                 __state = (
//                     hasPerk ? __instance.item.GetClone() : null,
//                     hasPerk
//                 );
//             }

//             [HarmonyPostfix]
//             public static void Postfix(
//                 HandItem_Food __instance,
//                 (Item? clone, bool active) __state
//                 )
//             {
//                 if (!__state.active)
//                     return;

//                 if (__state.clone == null)
//                     return;

//                 ENT_Player player = __instance.hand.GetPlayer();

//                 Inventory.instance.AddItemToInventoryScreen(
//                     new Vector3(0f, 0f, 1f),
//                     __state.clone,
//                     localSpacePosition: true,
//                     pushItems: true
//                 );

//                 player.RemovePerk(
//                     "nefariouswucklemod_dejavu_experimental",
//                     false
//                 );
//             }
//         }

//         [HarmonyPatch(typeof(HandItem_Buff), "StartBuff")]
//         public class DejaVuBuffPatch_Deprecated()
//         {
//             [HarmonyPrefix]
//             public static void Prefix(
//                 HandItem_Buff __instance,
//                 out (Item? clone, bool active) __state
//                 )
//             {
//                 if (__instance is HandItem_Buff_Grub)
//                 {
//                     __state = (null, false);
//                     return;
//                 }

//                 ENT_Player player = __instance.hand.GetPlayer();

//                 bool hasPerk = player.HasPerk(
//                     "nefariouswucklemod_dejavu_experimental"
//                 );

//                 __state = (
//                     hasPerk ? __instance.item.GetClone() : null,
//                     hasPerk
//                 );
//             }

//             [HarmonyPostfix]
//             public static void Postfix(
//                 HandItem_Buff __instance,
//                 (Item? clone, bool active) __state
//                 )
//             {
//                 if (!__state.active)
//                     return;

//                 if (__state.clone == null)
//                     return;

//                 ENT_Player player = __instance.hand.GetPlayer();

//                 Inventory.instance.AddItemToInventoryScreen(
//                     new Vector3(0f, 0f, 1f),
//                     __state.clone,
//                     localSpacePosition: true,
//                     pushItems: true
//                 );

//                 player.RemovePerk(
//                     "nefariouswucklemod_dejavu_experimental",
//                     false
//                 );
//             }
//         }

//         [HarmonyPatch(typeof(HandItem_BlinkEye), "StopUse")]
//         public class DejaVuEyePatch_Deprecated
//         {
//             private static readonly FieldInfo HoldTimeField =
//                     AccessTools.Field(typeof(HandItem_BlinkEye), "holdTime")!;

//             private static readonly FieldInfo QuickTimeField =
//                 AccessTools.Field(typeof(HandItem_BlinkEye), "quickTime")!;

//             [HarmonyPrefix]
//             public static void Prefix(
//                 HandItem_BlinkEye __instance,
//                 out (Item? clone, int uses, bool active, bool wasUsed, float holdTime, float quickTime) __state
//                 )
//             {
//                 ENT_Player player = __instance.hand.GetPlayer();

//                 bool hasPerk = player.HasPerk(
//                     "nefariouswucklemod_dejavu_experimental"
//                 );

//                 __state = (
//                     hasPerk ? __instance.item.GetClone() : null,
//                     int.TryParse(
//                         __instance.item.GetFirstDataStringByType("uses"),
//                         out int uses
//                     ) ? uses : 0,
//                     hasPerk,
//                     __instance.used,
//                     (float)HoldTimeField.GetValue(__instance)!,
//                     (float)QuickTimeField.GetValue(__instance)!
//                 );
//             }

//             [HarmonyPostfix]
//             public static void Postfix(
//                 HandItem_BlinkEye __instance,
//                 (Item? clone, int uses, bool active, bool wasUsed, float holdTime, float quickTime) __state
//                 )
//             {
//                 if (!__state.active || !__state.wasUsed)
//                     return;

//                 if (__state.holdTime < 0.2f && __state.quickTime <= 0f)
//                     return;

//                 ENT_Player player = __instance.hand.GetPlayer();

//                 if (__state.uses != 1 || !__instance.crushOnLastUse || player.HasInfiniteAmmo())
//                     return;

//                 Item newEye = __state.clone!;

//                 newEye.SetFirstDataStringsofType("uses", "3");

//                 Inventory.instance.AddItemToInventoryScreen(
//                     new Vector3(0f, 0f, 1f),
//                     newEye,
//                     localSpacePosition: true,
//                     pushItems: true
//                 );

//                 player.RemovePerk(
//                     "nefariouswucklemod_dejavu_experimental",
//                     false
//                 );
//             }
//         }
//     }
// }