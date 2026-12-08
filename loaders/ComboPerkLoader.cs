using System.Collections.Generic;
using NefariousWuckleMod.Perks;
using NefariousWuckleMod.Perks.Bindings;
using NefariousWuckleMod.Perks.Combinations;
using NefariousWuckleMod.Perks.Experimentals;
using NefariousWuckleMod.Perks.Standards;
using TrinketAndBindingFramework;
using UnityEngine;

namespace NefariousWuckleMod.Loaders
{
    public static class ComboPerkLoader
    {
        public static readonly List<ComboDefinition> comboPerks = new()
        {
            AugmentedArmory.Create(),
            ProprioceptiveDrift.Create(),
        };

        public static void RegisterPerks()
        {
            foreach (ComboDefinition comboPerk in comboPerks)
            {
                Perk perkToAdd = comboPerk.Perk;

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
        }
    }
}
