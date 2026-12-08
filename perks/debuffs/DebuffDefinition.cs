namespace NefariousWuckleMod.Perks.Debuffs
{
    public class DebuffDefinition : PerkDefinition
    {
        public DebuffDefinition(Perk perk)
            : base(perk)
        {
            Perk.spawnPool = Perk.PerkPool.never;

            //Perk.tags.Add("debuff");
        }
    }
}
