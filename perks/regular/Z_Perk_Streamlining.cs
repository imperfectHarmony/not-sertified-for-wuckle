using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Standards
{
    public static class Streamlining
    {
        private static PerkDefinition? instance;

        public static PerkDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Streamlining";
            perk.id = "nefariouswucklemod_streamlining_perk";
            perk.description = """
                (+)Improves air control by {streamlining_aircontrol%}%.
                (+){streamlining_speed%}% increased walk speed and jump height.
                """;
            perk.flavorText =
                "WARNING: Excessive aerodynamic optimization may result in uncontrollable aerial acceleration. Be mindful of low ceilings and other hazards.";
            perk.perkType = Perk.PerkType.standard;
            perk.canStack = false;
            perk.stackMax = 1;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 1f);
            perk.useBuff = true;
            perk.modules = new List<PerkModule> { new StreamliningDescriptionModule() };

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_streamlining_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "addAirControl",
                        maxAmount = 0.3f,
                        amount = 0.3f,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addSpeed",
                        maxAmount = 0.1f,
                        amount = 0.1f,
                    },
                    new BuffContainer.Buff
                    {
                        id = "addJump",
                        maxAmount = 0.1f,
                        amount = 0.1f,
                    },
                },
            };

            perk.cost = 0;

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T3_UnstoppableConviction", perk);

            instance = new PerkDefinition(perk);
            return instance;
        }

        [System.Serializable]
        public class StreamliningDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "streamlining_speed" && key != "streamlining_aircontrol")
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_streamlining_perk");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                switch (key)
                {
                    case "streamlining_speed":
                        return 0.1f * multiplier;
                    case "streamlining_aircontrol":
                        return 0.3f * multiplier;
                    default:
                        return float.NaN;
                }
            }
        }
    }
}
