using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using NefariousWuckleMod.Loaders;
using NefariousWuckleMod.Loggers;
using NefariousWuckleMod.Perks;
using NefariousWuckleMod.Perks.Bindings;
using NefariousWuckleMod.Perks.Combinations;
using NefariousWuckleMod.Perks.Debuffs;
using NefariousWuckleMod.Perks.Experimentals;
using NefariousWuckleMod.Perks.Standards;
using UnityEngine;

namespace NefariousWuckleMod.Loaders
{
    public static class PrimaryLoader
    {
        private static bool registered = false;

        public static void Initialize()
        {
            Debug.Log("[NefariousWuckleMod] Initializing...");
        }

        private static void AddTags(Perk perk, params string[] tags)
        {
            perk.tags ??= new List<string>();

            foreach (string tag in tags)
            {
                if (!perk.tags.Contains(tag))
                    perk.tags.Add(tag);
            }
        }

        [HarmonyPatch(typeof(CL_AssetManager), "Initialize")]
        public static class AssetRegistration
        {
            [HarmonyPostfix]
            public static void Postfix()
            {
                if (registered)
                    return;

                WKAssetDatabase database = ScriptableObject.CreateInstance<WKAssetDatabase>();

                database.id = "nefariousWuckleModPerks";

                PerkDatabase.Clear();

                List<BindingDefinition> bindings = BindingLoader.Bindings;

                List<ExperimentalDefinition> exPerks = ExPerkLoader.exPerks;

                List<PerkDefinition> regPerks = PerkLoader.Perks;

                List<DebuffDefinition> debuffPerks = new List<DebuffDefinition>
                {
                    PeripheralWhiplash.Create(),
                };

                List<ComboDefinition> comboPerks = ComboPerkLoader.comboPerks;

                List<PerkDefinition> allDefinitions = new();

                DeathLoader.Initialize();

                foreach (BindingDefinition bindingPerk in bindings)
                {
                    AddTags(bindingPerk.Perk, "binding", "nefariouswucklemod");

                    database.perkAssets.Add(bindingPerk.Perk);
                    PerkDatabase.Add(bindingPerk.Perk);

                    Debug.Log($"[NefariousWuckleMod] Registered Binding {bindingPerk.Perk.title}");
                }

                foreach (ExperimentalDefinition exPerk in exPerks)
                {
                    AddTags(exPerk.Perk, "unstable", "experimental", "nefariouswucklemod");

                    database.perkAssets.Add(exPerk.Perk);
                    PerkDatabase.Add(exPerk.Perk);

                    Debug.Log(
                        $"[NefariousWuckleMod] Registered Experimental Perk {exPerk.Perk.title}"
                    );
                }

                foreach (PerkDefinition regPerk in regPerks)
                {
                    AddTags(regPerk.Perk, "standard", "nefariouswucklemod");

                    database.perkAssets.Add(regPerk.Perk);
                    PerkDatabase.Add(regPerk.Perk);

                    Debug.Log($"[NefariousWuckleMod] Registered Perk {regPerk.Perk.title}");
                }

                foreach (ComboDefinition comboPerk in comboPerks)
                {
                    AddTags(comboPerk.Perk, "combination", "nefariouswucklemod");
                    database.perkAssets.Add(comboPerk.Perk);
                    PerkDatabase.Add(comboPerk.Perk);

                    Debug.Log(
                        $"[NefariousWuckleMod] Registered Combination Perk {comboPerk.Perk.title}"
                    );
                }

                foreach (DebuffDefinition debuffPerk in debuffPerks)
                {
                    AddTags(debuffPerk.Perk, "debuff", "nefariouswucklemod");

                    database.perkAssets.Add(debuffPerk.Perk);
                    PerkDatabase.Add(debuffPerk.Perk);

                    Debug.Log($"[NefariousWuckleMod] Registered Debuff {debuffPerk.Perk.title}");
                }

                // Debug.Log("[NefariousWuckleMod] Checking registered perk assets...");

                // for (int i = 0; i < database.perkAssets.Count; i++)
                // {
                //     Perk perk = database.perkAssets[i];

                //     if (perk == null)
                //     {
                //         Debug.LogError($"[NefariousWuckleMod] NULL PERK AT INDEX {i}");

                //         continue;
                //     }

                //     if (string.IsNullOrEmpty(perk.id))
                //     {
                //         Debug.LogError(
                //             $"[NefariousWuckleMod] EMPTY PERK ID AT INDEX {i}: "
                //                 + $"Name={perk.name}, Title={perk.title}"
                //         );
                //     }

                //     if (perk.spawnSettings == null)
                //     {
                //         Debug.LogError(
                //             $"[NefariousWuckleMod] MISSING SPAWN SETTINGS: {perk.title}"
                //         );
                //     }
                // }

                if (NefariousPlugin.DedicatedPerkPage.Value)
                {
                    foreach (Perk perk in database.perkAssets)
                    {
                        perk.spawnPool = Perk.PerkPool.never;
                    }

                    Debug.Log(
                        $"[NefariousWuckleMod] Dedicated perk page enabled. "
                            + $"Stored {PerkDatabase.Perks.Count} perks for dedicated selection."
                    );
                }

                CL_AssetManager.AddNewDatabase(database.id, database);

                Debug.Log("[NefariousWuckleMod] Added perks to the main game database.");

                CL_AssetManager.AddNewDatabase(database.id, database);

                if (NefariousPlugin.HasTrinketFramework)
                {
                    BindingLoader.RegisterBindings();
                    PerkLoader.RegisterPerks();
                    ExPerkLoader.RegisterPerks();
                    ComboPerkLoader.RegisterPerks();

                    Debug.Log("[NefariousWuckleMod] Registered framework integrations.");
                }
                else
                {
                    Debug.LogWarning(
                        "[NefariousWuckleMod] TrinketAndBindingFramework not found. "
                            + "Skipping framework-dependent registrations."
                    );
                }

                // registering events
                EventRegistry.RegisterAll();

                registered = true;
                Debug.Log("[NefariousWuckleMod] Registration finished");
            }
        }
    }
}
