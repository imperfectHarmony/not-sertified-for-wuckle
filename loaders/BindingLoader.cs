using System.Collections.Generic;
using NefariousWuckleMod.Perks.Bindings;
using TrinketAndBindingFramework;

namespace NefariousWuckleMod.Loaders
{
    public static class BindingLoader
    {
        public static readonly List<BindingDefinition> Bindings = new()
        {
            Butterfingers.Create(),
            // Comboed.Create(),
            FragilityAwful.Create(),
            Fragility.Create(),
        };

        public static void RegisterBindings()
        {
            foreach (BindingDefinition binding in Bindings)
            {
                Perk perk = binding.Perk;

                TrinketRegistry.RegisterBinding(
                    id: perk.id,
                    title: perk.title,
                    description: perk.description,
                    flavorText: perk.flavorText,
                    cost: perk.cost,
                    scoreMultiplierBonus: binding.ScoreMultiplierBonus,
                    scoreBonus: binding.ScoreBonus,
                    icon: perk.icon,
                    perksToGrantFactory: () => new List<Perk> { perk }
                );
            }
            ;

            TrinketRegistry.RegisterMutexGroup(
                "fragility_mutex",
                "nefariouswucklemod_fragility_binding",
                "nefariouswucklemod_fragilityawful_binding"
            );
        }
    }
}
