namespace NefariousWuckleMod.Perks.Experimentals
{
    public class ExperimentalDefinition : PerkDefinition
    {
        public ExperimentalDefinition(Perk perk)
            : base(perk)
        {
            Perk.spawnPool = Perk.PerkPool.unstable;

            //Perk.tags.Add("unstable");
            //Perk.tags.Add("experimental");
        }
    }
}
