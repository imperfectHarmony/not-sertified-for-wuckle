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
    public static class PerkLoader
    {
        public static readonly List<PerkDefinition> Perks = new()
        {
            CachexicInstinct.Create(),
            Dividends.Create(),
            CatalyticMembrane.Create(),
            MaladaptiveChitin.Create(),
            PeripheralDosing.Create(),
            Streamlining.Create(),
        };

        public static void RegisterPerks()
        {
            foreach (PerkDefinition perk in Perks)
            {
                Perk perkToAdd = perk.Perk;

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
