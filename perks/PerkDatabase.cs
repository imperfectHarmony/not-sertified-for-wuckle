using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NefariousWuckleMod
{
    public static class PerkDatabase
    {
        public static readonly List<Perk> Perks = new List<Perk>();

        private static readonly HashSet<Perk> SeenPerks = new HashSet<Perk>();

        public static void Clear()
        {
            Perks.Clear();
            SeenPerks.Clear();
        }

        public static void ClearHashSet()
        {
            SeenPerks.Clear();
        }

        public static void Add(Perk perk)
        {
            if (perk != null && !Perks.Contains(perk))
                Perks.Add(perk);
        }

        public static Perk? GetRandomPerk(params string[] requiredTags)
        {
            List<Perk> eligible = Perks
                .Where(perk =>
                    perk != null
                    && perk.tags != null
                    && requiredTags.All(tag => perk.tags.Contains(tag))
                    && perk.CanSpawn()
                    && !SeenPerks.Contains(perk)
                    && !perk.tags.Contains("combination")
                )
                .ToList();

            if (eligible.Count == 0)
                return null;

            Perk selected = eligible[UnityEngine.Random.Range(0, eligible.Count)];

            SeenPerks.Add(selected);

            return selected;
        }
    }
}
