using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Loaders
{
    public static class DeathLoader
    {
        private const string DeathMessageGroup = "deathmessages";

        //private static bool registered = false;

        private static readonly Dictionary<string, string> customDeaths = new Dictionary<
            string,
            string
        >
        {
            { "peripheralwhiplash", "IRREVERSIBLE OVEREXPOSURE" },
        };

        public static void Initialize()
        {
            Debug.Log("[NefariousWuckleMod] Initializing custom deaths...");

            RegisterDeaths();
        }

        public static void RegisterDeaths()
        {
            var localization = CL_LocalizationManager.currentLocalization;

            if (localization == null)
            {
                Debug.LogWarning("[NefariousWuckleMod] Localization not loaded yet.");
                return;
            }

            var group = localization.textGroups.Find(g => g.id == DeathMessageGroup);

            if (group == null)
            {
                Debug.LogWarning("[NefariousWuckleMod] Death message group not found.");
                return;
            }

            foreach (var death in customDeaths)
            {
                group.lines[death.Key] = death.Value;

                Debug.Log($"[NefariousWuckleMod] Registered death message: {death.Key}");
            }

            //registered = true;
        }

        [HarmonyPatch(typeof(CL_LocalizationManager), "Awake")]
        public static class LocalizationLoadedPatch
        {
            [HarmonyPostfix]
            public static void Postfix()
            {
                RegisterDeaths();
            }
        }
    }
}
