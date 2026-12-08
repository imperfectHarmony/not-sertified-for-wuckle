using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Patches
{
    [HarmonyPatch(typeof(App_PerkPage), nameof(App_PerkPage.GetRandomPerk))]
    public static class GetRandomPerkDebugPatch
    {
        private static int calls;

        [HarmonyPrefix]
        public static void Prefix(List<Perk> perkList)
        {
            if (perkList == null || calls >= 4)
                return;

            calls++;

            Debug.Log($"[NefariousWuckleMod] === PERK POOL #{calls} ===");

            foreach (Perk perk in perkList)
            {
                if (perk == null)
                    continue;

                Debug.Log(
                    $"Title: '{perk.title}' | "
                        + $"ID: '{perk.id}' | "
                        + $"Weight: {perk.spawnSettings.GetEffectiveSpawnChance()}"
                );
            }
        }
    }
}
