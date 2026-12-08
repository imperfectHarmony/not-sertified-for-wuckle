namespace NefariousWuckleMod.Perks.Bindings
{
    public class BindingDefinition : PerkDefinition
    {
        public float ScoreMultiplierBonus { get; set; }
        public float ScoreBonus { get; set; }

        public BindingDefinition(Perk perk, float scoreMultiplierBonus = 0f, float scoreBonus = 0f)
            : base(perk)
        {
            ScoreMultiplierBonus = scoreMultiplierBonus;
            ScoreBonus = scoreBonus;

            Perk.spawnPool = Perk.PerkPool.never;

            //Perk.tags.Add("binding");
        }
    }
}
