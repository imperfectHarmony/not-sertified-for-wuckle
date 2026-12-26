using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using NefariousWuckleMod.Loaders;
using NefariousWuckleMod.Loggers;
using NefariousWuckleMod.MonoBehaviours;
using NefariousWuckleMod.Patches;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NefariousWuckleMod
{
    [BepInPlugin("com.NefariousWuckleMod", "Nefarious Wuckle Mod", "1.3.1")]
    [BepInDependency(
        TrinketAndBindingFramework.Plugin.GUID,
        BepInDependency.DependencyFlags.SoftDependency
    )]
    public class NefariousPlugin : BaseUnityPlugin
    {
        public static bool HasTrinketFramework =>
            Chainloader.PluginInfos.ContainsKey(TrinketAndBindingFramework.Plugin.GUID);

        // general config
        public static ConfigEntry<bool> AbyssPerkPage = null!;
        public static ConfigEntry<bool> DedicatedPerkPage = null!;
        public static ConfigEntry<float> BasePerkChance = null!;

        // perks
        public static ConfigEntry<bool> AugmentedArmoryAmmoAddition = null!;
        public static ConfigEntry<bool> CatalyticMembraneTrinkets = null!;
        public static ConfigEntry<bool> CatalyticMembraneBindings = null!;

        // chances
        public static ConfigEntry<float> AugmentedArmoryBaseChance = null!;
        public static ConfigEntry<float> ButterfingersDropChance = null!;
        public static ConfigEntry<float> DejaVuBaseChance = null!;
        public static ConfigEntry<float> DividendsBaseChance = null!;

        // cooldowns
        public static ConfigEntry<int> TheBrinkCooldown = null!;

        // debug
        // private ConfigEntry<KeyboardShortcut> AssetDumpKey = null!;
        // private ConfigEntry<KeyboardShortcut> PerkLoggerKey = null!;

        private void Awake()
        {
            // general
            DedicatedPerkPage = Config.Bind(
                "General",
                "Use Dedicated Perk Page",
                false,
                "Generate an additional Perk Page in Upgrade Consoles dedicated to these perks. Modded perks from this mod will ONLY appear in the additional Perk Page if enabled."
            );
            AbyssPerkPage = Config.Bind(
                "General",
                "Use Abyss Terminal Perk Page",
                false,
                "Adds a choice of standard perk to the Upgrade Console in Interlude: Evacuation. Respects Dedicated Perk Page."
            );
            BasePerkChance = Config.Bind(
                "General",
                "Base Perk Weight",
                3f,
                "Base weight for modded perks in the Upgrade Console. Vanilla perks use weight 1. Has no effect if Use Dedicated Perk Page is enabled."
            );
            // toggles
            AugmentedArmoryAmmoAddition = Config.Bind(
                "Toggles",
                "Augmented Armory: Ammo Addition or Ammo Conservation?",
                true,
                "Set to TRUE to make Augmented Armory give weapons additional ammunition. Set to FALSE to make Augmented Armory give a chance to conserve ammunition."
            );
            CatalyticMembraneTrinkets = Config.Bind(
                "Toggles",
                "Catalytic Membrane: Can Duplicate Trinkets",
                false,
                "Allow the Catalytic Membrane perk to target Trinkets. UNTESTED."
            );
            CatalyticMembraneBindings = Config.Bind(
                "Toggles",
                "Catalytic Membrane: Can Duplicate Bindings",
                false,
                "Allow the Catalytic Membrane perk to target Bindings."
            );

            // chances
            AugmentedArmoryBaseChance = Config.Bind(
                "Chances",
                "Augmented Armory: Base Chance",
                0.4f,
                """
                Base percentage chance for the Augmented Armory perk to conserve ammunition. 
                If Ammo Addition is TRUE, the base increase to ammunition capacity.
                1 is a 100% chance/increase.
                """
            );
            ButterfingersDropChance = Config.Bind(
                "Chances",
                "Butterfingers: Base Chance",
                0.4f,
                """
                Base chance for Butterfingers to force you to drop a held item.
                """
            );
            DejaVuBaseChance = Config.Bind(
                "Chances",
                "Deja Vu: Base Chance",
                0.33f,
                "Base chance for the Deja Vu perk to duplicate consumables. 1 is a 100% chance."
            );
            DividendsBaseChance = Config.Bind(
                "Chances",
                "Dividends: Base Chance",
                0.4f,
                "Base percentage of roach value for the Dividends perk to refund. 1 is a 100% chance."
            );

            // cooldowns
            TheBrinkCooldown = Config.Bind(
                "Cooldowns",
                "The Brink: Cooldown",
                90,
                "Cooldown for each hand on The Brink."
            );

            // debug
            // AssetDumpKey = Config.Bind(
            //     "Debug",
            //     "Asset Dump Key",
            //     new KeyboardShortcut(KeyCode.F8),
            //     "Dumps loaded audio and particle assets. For debugging."
            // );
            // PerkLoggerKey = Config.Bind(
            //     "Debug",
            //     "Perk Logger Key",
            //     new KeyboardShortcut(KeyCode.F9),
            //     "Runs a series of checks on all Perks in the database of White Knuckle. For debugging."
            // );

            Harmony harmony = new Harmony("com.NefariousWuckleMod");

            harmony.PatchAll();

            DoubleJumpOverridePatch.PatchAll(harmony);

            var method = AccessTools.Method(typeof(OS_Filesystem), "Initialize");

            Debug.Log("[NefariousWuckleMod] Initialize method found: " + (method != null));

            Debug.Log("[NefariousWuckleMod] Initialize patched: " + Harmony.GetPatchInfo(method));

            Logger.LogInfo("[NefariousWuckleMod] engaging nefarious wuckle deeds");

            PrimaryLoader.Initialize();

            GameObject membraneRunner = new GameObject("CatMembraneCoroutineRunner");
            UnityEngine.Object.DontDestroyOnLoad(membraneRunner);
            membraneRunner.AddComponent<CatMembraneCoroutineRunner>();

            GameObject combinationManager = new GameObject("CombinationManager");
            UnityEngine.Object.DontDestroyOnLoad(combinationManager);
            combinationManager.AddComponent<CombinationManager>();
        }

        private void OnSceneLoad(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Game-Main")
            {
                return;
            }
            CommandConsole.hasCheated = true;
        }

        [HarmonyPatch(typeof(M_Gamemode), "Initialize")]
        public static class NoCheatsPatch
        {
            private static void Postfix(M_Gamemode __instance)
            {
                __instance.allowLeaderboardScoring = false;
                __instance.allowCheatedScores = false;

                Debug.Log("[Nefarious Wuckle Mod] Leaderboards disabled");
            }
        }

        private void Update()
        {
            // if (AssetDumpKey.Value.IsDown())
            // {
            //     Logger.LogInfo("[NefariousWuckleMod] Running asset diagnostics...");

            //     ParticleLogger.Dump();
            //     AudioLogger.Dump();

            //     ParticleInspector.Dump();

            //     Logger.LogInfo("[NefariousWuckleMod] Asset diagnostics complete.");
            // }

            // if (PerkLoggerKey.Value.IsDown())
            // {
            //     if (ENT_Player.GetPlayer() == null)
            //     {
            //         Logger.LogWarning(
            //             "[NefariousWuckleMod] Cannot run perk diagnostics: no player found."
            //         );

            //         return;
            //     }

            //     WKAssetDatabase db = CL_AssetManager.GetFullCombinedAssetDatabase();

            //     if (db != null)
            //         PerkLogger.RunAllChecks(db.perkAssets);
            // }
        }
    }
}
