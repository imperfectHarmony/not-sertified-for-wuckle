using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NefariousWuckleMod.Loggers
{
    public static class PerkLogger
    {
        private const string Prefix = "[NefariousWuckleMod]";

        public static void ValidatePerkDatabase(List<Perk> perks, StringBuilder output)
        {
            output.AppendLine("=== PERK DATABASE VALIDATION ===");

            if (perks == null)
            {
                output.AppendLine("ERROR: Perk database is NULL!");
                return;
            }

            for (int i = 0; i < perks.Count; i++)
            {
                Perk perk = perks[i];

                if (perk == null)
                {
                    output.AppendLine($"ERROR: NULL PERK AT INDEX {i}");
                    continue;
                }

                if (string.IsNullOrEmpty(perk.id))
                    output.AppendLine($"ERROR: EMPTY ID: {perk.title}");

                if (perk.spawnSettings == null)
                    output.AppendLine($"ERROR: MISSING SPAWN SETTINGS: {perk.title}");

                if (string.IsNullOrEmpty(perk.title))
                    output.AppendLine($"WARNING: MISSING TITLE: {perk.id}");

                if (string.IsNullOrEmpty(perk.description))
                    output.AppendLine($"WARNING: EMPTY DESCRIPTION: {perk.id}");
            }

            output.AppendLine("Database validation complete.");
            output.AppendLine();
        }

        public static void TestPerkDescriptions(List<Perk> perks, StringBuilder output)
        {
            output.AppendLine("=== PERK DESCRIPTION TESTS ===");

            if (perks == null)
            {
                output.AppendLine("ERROR: Perk database is NULL!");
                return;
            }

            foreach (Perk perk in perks)
            {
                if (perk == null)
                    continue;

                output.AppendLine($"Testing description: {perk.id}");

                try
                {
                    string description = perk.GetDescription(false, false, false, false);

                    output.AppendLine($"SUCCESS: {perk.id} (Length: {description?.Length ?? 0})");
                }
                catch (Exception ex)
                {
                    output.AppendLine($"DESCRIPTION FAILURE: {perk.id} | {perk.title}");

                    output.AppendLine(ex.ToString());
                }

                output.AppendLine("--------------------------------");
            }

            output.AppendLine("Description testing complete.");
            output.AppendLine();
        }

        public static void LogPerkDatabase(List<Perk> perks, StringBuilder output)
        {
            output.AppendLine("=== REGISTERED PERK OVERVIEW ===");

            if (perks == null)
            {
                output.AppendLine("ERROR: Perk database is NULL!");
                return;
            }

            foreach (Perk perk in perks)
            {
                if (perk == null)
                    continue;

                output.AppendLine(
                    $"ID: {perk.id} | "
                        + $"Title: {perk.title} | "
                        + $"Pool: {perk.spawnPool} | "
                        + $"Type: {perk.perkType} | "
                        + $"Cost: {perk.cost} | "
                        + $"SpawnSettings Null: {perk.spawnSettings == null}"
                );
            }

            output.AppendLine();
        }

        public static void RunAllChecks(List<Perk> perks)
        {
            Debug.Log($"{Prefix} Running all perk diagnostics...");

            StringBuilder output = new StringBuilder();

            output.AppendLine("========================================");
            output.AppendLine(" NEFARIOUS WUCKLE MOD - PERK DIAGNOSTICS");
            output.AppendLine($" Date: {DateTime.Now}");
            output.AppendLine("========================================");
            output.AppendLine();

            ValidatePerkDatabase(perks, output);
            TestPerkDescriptions(perks, output);
            LogPerkDatabase(perks, output);

            AssetDumpUtility.Save(
                "PerkLogger",
                "AssetDumps",
                "PerkDiagnostics.txt",
                output.ToString()
            );

            Debug.Log($"{Prefix} Perk diagnostics saved.");
        }
    }
}
