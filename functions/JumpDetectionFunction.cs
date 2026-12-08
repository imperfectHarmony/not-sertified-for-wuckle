using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Functions
{
    public static class JumpDetectionFunction
    {
        private static readonly HashSet<ENT_Player> ActiveJumps = new();
        private static readonly HashSet<ENT_Player> PendingJumps = new();
        private static readonly Dictionary<ENT_Player, Vector3> OriginalVelocities = new();

        public static void BeginJump(ENT_Player player, Vector3 velocity)
        {
            ActiveJumps.Add(player);
            PendingJumps.Remove(player);
            OriginalVelocities[player] = velocity;
        }

        public static void MarkPerkJump(ENT_Player player)
        {
            if (ActiveJumps.Contains(player))
                PendingJumps.Add(player);
        }

        public static void FinishJump(ENT_Player player, bool consumedExtraJump)
        {
            if (!ActiveJumps.Contains(player))
                return;

            if (consumedExtraJump)
                PendingJumps.Add(player);

            if (PendingJumps.Contains(player))
            {
                OriginalVelocities.TryGetValue(player, out Vector3 velocity);
                ExtraJumpEvents.Invoke(player, velocity);
            }

            ActiveJumps.Remove(player);
            PendingJumps.Remove(player);
            OriginalVelocities.Remove(player);
        }

        [HarmonyPatch(typeof(PerkModule), "AttemptDoubleJump")]
        public static class BaseDoubleJumpDetector
        {
            [HarmonyPostfix]
            public static void Postfix(bool __result)
            {
                if (!__result)
                    return;

                ENT_Player player = ENT_Player.GetPlayer();

                if (player != null)
                    MarkPerkJump(player);
            }
        }
    }

    public static class ExtraJumpEvents
    {
        public static event Action<ENT_Player>? OnExtraJump;

        public static event Action<ENT_Player, Vector3?>? OnExtraJumpWithVelocity;

        public static void Invoke(ENT_Player player, Vector3? velocity = null)
        {
            OnExtraJump?.Invoke(player);
            OnExtraJumpWithVelocity?.Invoke(player, velocity);
        }
    }
}
