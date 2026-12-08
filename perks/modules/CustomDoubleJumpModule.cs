using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Modules
{
    public class CustomDoubleJumpModule : PerkModule
    {
        private int jumpsRemaining;
        private ENT_Player? player;

        public virtual int MaximumJumps => 1;

        public override void Initialize(Perk p, bool firstTime)
        {
            base.Initialize(p, firstTime);

            player = ENT_Player.GetPlayer();
            jumpsRemaining = MaximumJumps;
        }

        public override void Update()
        {
            base.Update();

            if (player == null)
                return;

            if (player.HasPlayerStateFlag("isGrounded"))
            {
                jumpsRemaining = MaximumJumps;
            }
        }

        public override string GetCounterString()
        {
            return jumpsRemaining > 0 ? jumpsRemaining.ToString() : "";
        }

        public virtual bool CanDoubleJump()
        {
            return jumpsRemaining > 0;
        }

        public virtual bool ConsumeDoubleJump(out bool overrideForce)
        {
            overrideForce = false;

            if (!CanDoubleJump())
                return false;

            jumpsRemaining--;

            return true;
        }
    }

    [HarmonyPatch(typeof(PerkModule), "CanProvideDoubleJump")]
    public static class DoubleJumpAvailabilityPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(PerkModule __instance, ref bool __result)
        {
            if (__instance is CustomDoubleJumpModule module)
            {
                __result = module.CanDoubleJump();
                return false;
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(PerkModule), "AttemptDoubleJump")]
    public static class DoubleJumpConsumptionPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(PerkModule __instance, ref bool __0, ref bool __result)
        {
            if (__instance is CustomDoubleJumpModule module)
            {
                __result = module.ConsumeDoubleJump(out __0);
                return false;
            }

            return true;
        }
    }
}
