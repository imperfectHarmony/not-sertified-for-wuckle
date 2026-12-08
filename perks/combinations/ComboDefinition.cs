namespace NefariousWuckleMod.Perks.Combinations
{
    public class ComboDefinition : PerkDefinition
    {
        public string[] FirstSlotPerks { get; }
        public string[] SecondSlotPerks { get; }

        public string[] PreservedPerks { get; }

        public ComboDefinition(
            Perk perk,
            string[] firstSlotPerks,
            string[] secondSlotPerks,
            string[]? preservedPerks = null
        )
            : base(perk)
        {
            FirstSlotPerks = firstSlotPerks;
            SecondSlotPerks = secondSlotPerks;
            PreservedPerks = preservedPerks ?? Array.Empty<string>();

            Perk.spawnPool = Perk.PerkPool.never;
            //Perk.tags.Add("combination");
        }
    }
}
