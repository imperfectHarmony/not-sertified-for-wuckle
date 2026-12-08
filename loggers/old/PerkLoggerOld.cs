// using System;
// using System.Collections.Generic;
// using UnityEngine;

// namespace NefariousWuckleMod.Loggers
// {
//     public static class PerkLogger
//     {
//         private const string Prefix = "[NefariousWuckleMod]";

//         public static void ValidatePerkDatabase(List<Perk> perks)
//         {
//             Debug.Log($"{Prefix} Starting perk database validation...");

//             if (perks == null)
//             {
//                 Debug.LogError($"{Prefix} Perk database is NULL!");
//                 return;
//             }

//             for (int i = 0; i < perks.Count; i++)
//             {
//                 Perk perk = perks[i];

//                 if (perk == null)
//                 {
//                     Debug.LogError($"{Prefix} NULL PERK AT INDEX {i}");
//                     continue;
//                 }

//                 if (string.IsNullOrEmpty(perk.id))
//                     Debug.LogError($"{Prefix} EMPTY ID: {perk.title}");

//                 if (perk.spawnSettings == null)
//                     Debug.LogError($"{Prefix} MISSING SPAWN SETTINGS: {perk.title}");

//                 if (string.IsNullOrEmpty(perk.title))
//                     Debug.LogWarning($"{Prefix} MISSING TITLE: {perk.id}");

//                 if (string.IsNullOrEmpty(perk.description))
//                     Debug.LogWarning($"{Prefix} EMPTY DESCRIPTION: {perk.id}");
//             }

//             Debug.Log($"{Prefix} Perk database validation complete.");
//         }

//         public static void TestPerkDescriptions(List<Perk> perks)
//         {
//             Debug.Log($"{Prefix} Testing perk descriptions...");

//             if (perks == null)
//                 return;

//             foreach (Perk perk in perks)
//             {
//                 if (perk == null)
//                     continue;

//                 try
//                 {
//                     Debug.Log($"{Prefix} Testing description: {perk.id}");

//                     string description = perk.GetDescription(false, false, false, false);

//                     Debug.Log(
//                         $"{Prefix} Description OK: {perk.id} "
//                             + $"(Length: {description?.Length ?? 0})"
//                     );
//                 }
//                 catch (Exception ex)
//                 {
//                     Debug.LogError($"{Prefix} DESCRIPTION FAILURE: " + $"{perk.id} | {perk.title}");

//                     Debug.LogException(ex);
//                 }
//             }

//             Debug.Log($"{Prefix} Description testing complete.");
//         }

//         public static void LogPerkDatabase(List<Perk> perks)
//         {
//             Debug.Log($"{Prefix} Registered Perk Overview:");

//             if (perks == null)
//                 return;

//             foreach (Perk perk in perks)
//             {
//                 if (perk == null)
//                     continue;

//                 Debug.Log(
//                     $"{Prefix} ID: {perk.id} | "
//                         + $"Title: {perk.title} | "
//                         + $"Pool: {perk.spawnPool} | "
//                         + $"Type: {perk.perkType} | "
//                         + $"Cost: {perk.cost} | "
//                         + $"SpawnSettings Null: {perk.spawnSettings == null}"
//                 );
//             }
//         }

//         public static void RunAllChecks(List<Perk> perks)
//         {
//             Debug.Log($"{Prefix} Running all perk diagnostics...");

//             ValidatePerkDatabase(perks);
//             TestPerkDescriptions(perks);
//             LogPerkDatabase(perks);

//             Debug.Log($"{Prefix} All perk diagnostics finished.");
//         }
//     }
// }
