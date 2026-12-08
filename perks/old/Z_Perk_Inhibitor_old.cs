// using UnityEngine;
// using System.Reflection;

// namespace NefariousWuckleMod.Perks
// {
//     public static class Inhibitor_Deprecated
//     {
//         private static PerkDefinition? instance;
//         public static PerkDefinition Create()
//         {
//             if (instance != null)
//                 return instance;

//             Perk perk = ScriptableObject.CreateInstance<Perk>();
//             perk.title = "Inhibitor";
//             perk.id = "nefariouswucklemod_inhibitor_perk";
//             perk.description = """
//             (+) Removes all stacks of a random perk and adds them back with an additional stack.
//             (-) Can only be taken once.
//             """;
//             perk.flavorText = "Must be expired.";
//             perk.perkType = Perk.PerkType.orange;
//             perk.canStack = false;
//             perk.stackMax = 1;
//             perk.useBuff = false;
//             perk.modules = new List<PerkModule>
//             {
//                 new InhibitorPerkModule()
//             };

//             perk.cost = 5;

//             PerkDefinition.FetchVanillaPerkAssets("Perk_SystemReorganization", perk);

//             perk.buff = new BuffContainer
//             {
//                 id = "nefariouswucklemod_inhibitor_buff",
//                 loseOverTime = false,
//                 loseRate = 0f,
//                 buffTime = 1f,
//                 multiplier = 1f,
//                 loseRateEffectedByPerks = false,
//                 buffs = new List<BuffContainer.Buff>
//                 {
//                     new BuffContainer.Buff
//                     {
//                         id = "buffTimeMult",
//                         maxAmount = 0.25f,
//                         amount = 0.25f
//                     }
//                 }
//             };

//             instance = new PerkDefinition(
//                 perk
//             );
//             return instance;
//         }

//     }

//     public class InhibitorPerkModule_Deprecated : PerkModule
//     {
//         private bool activated;

//         private ENT_Player? GetPlayer(Perk p)
//         {
//             FieldInfo field = typeof(Perk).GetField("player", BindingFlags.Instance | BindingFlags.NonPublic);

//             return field?.GetValue(p) as ENT_Player;
//         }

//         public override void Initialize(Perk p, bool firstTime)
//         {
//             base.Initialize(p, firstTime);

//             if (!firstTime || activated)
//                 return;

//             activated = true;

//             ENT_Player? player = GetPlayer(p);

//             if (player == null)
//                 return;

//             var database = CL_AssetManager.GetFullCombinedAssetDatabase();

//             if (database?.perkAssets == null)
//             {
//                 Debug.LogWarning("[Inhibitor] Perk database unavailable!");
//                 return;
//             }

//             var candidates = new List<(Perk Owned, Perk Original)>();

//             foreach (Perk owned in player.perks)
//             {
//                 if (owned == null)
//                     continue;

//                 Perk original = database.perkAssets.FirstOrDefault(
//                     asset => asset != null && asset.id == owned.id
//                 );

//                 // Debug.Log(
//                 //     $"[Inhibitor] Checking {owned.id} | " +
//                 //     $"CanStack: {owned.canStack} | " +
//                 //     $"Stacks: {owned.stackAmount} | " +
//                 //     $"Runtime Max: {owned.stackMax} | " +
//                 //     $"Database Found: {original != null} | " +
//                 //     $"Database Max: {original?.stackMax}"
//                 // );

//                 if (owned.id == p.id)
//                     continue;

//                 // if (!owned.canStack)
//                 //     continue;

//                 if (original == null)
//                     continue;

//                 if (owned.stackAmount >= original.stackMax)
//                     continue;

//                 if (owned.perkType == Perk.PerkType.trinket && !NefariousPlugin.InhibitorTrinkets.Value)
//                     continue;

//                 if (owned.perkType == Perk.PerkType.binding && !NefariousPlugin.InhibitorBindings.Value)
//                     continue;

//                 candidates.Add((owned, original));
//             }

//             if (candidates.Count == 0)
//             {
//                 Debug.LogWarning("[Inhibitor] No eligible perks found!");
//                 return;
//             }

//             var selected = candidates[
//                 UnityEngine.Random.Range(0, candidates.Count)
//             ];

//             int newStackAmount = selected.Owned.stackAmount + 1;

//             player.RemovePerk(selected.Owned, true);
//             player.AddPerk(selected.Original, newStackAmount);

//             Debug.Log(
//                 $"[Inhibitor] Duplicated {selected.Owned.id}: " +
//                 $"{newStackAmount} stacks"
//             );
//         }
//         public override void AddModule(int amount = 1, bool firstTime = true)
//         {
//             base.AddModule(amount, firstTime);
//         }
//     }
// }