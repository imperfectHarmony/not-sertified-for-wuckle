using System.Collections.Generic;
using NefariousWuckleMod.Perks;
using NefariousWuckleMod.Perks.Bindings;
using NefariousWuckleMod.Perks.Experimentals;
using NefariousWuckleMod.Perks.Standards;
using TrinketAndBindingFramework;

namespace NefariousWuckleMod.Loaders
{
    public static class ExPerkLoader
    {
        public static readonly List<ExperimentalDefinition> exPerks =
            new List<ExperimentalDefinition>
            {
                BleedingEdge.Create(),
                DejaVu.Create(),
                PolarityShift.Create(),
                TheBrink.Create(),
            };

        public static void RegisterPerks()
        {
            foreach (ExperimentalDefinition exPerk in exPerks)
            {
                Perk perkToAdd = exPerk.Perk;

                TrinketRegistry.RegisterTrinket(
                    id: "cici_perk_" + perkToAdd.id,
                    title: perkToAdd.title,
                    description: perkToAdd.description,
                    flavorText: perkToAdd.flavorText,
                    cost: 1,
                    icon: perkToAdd.icon,
                    perksToGrantFactory: () => new List<Perk> { perkToAdd }
                );
            }

            TrinketRegistry.RegisterMutexGroup(
                "holddrop_mutex",
                "cici_perk_nefariouswucklemod_thebrink_experimental",
                "cici_perk_Perk_AutotomousAwakening",
                "cici_perk_Perk_AutotomousSkeleton",
                "cici_perk_Perk_AutotomousSkeleton_Piton",
                "cici_perk_Perk_PartialAwakening"
            );

            TrinketRegistry.RegisterMutexGroup(
                "polarity_mutex",
                "cici_perk_nefariouswucklemod_polarityshift_experimental",
                "cici_perk_Perk_FractalImplant"
            );

            TrinketRegistry.RegisterMutexGroup(
                "jump_mutex",
                "cici_perk_nefariouswucklemod_polarityshift_experimental",
                "cici_perk_nefariouswucklemod_proprioceptivedrift_perk"
            );
        }
    }
}
