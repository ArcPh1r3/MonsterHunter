namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class TarMastery : BaseEnchantment<TarMastery>
    {
        public override string nameToken => EnchantmentCatalog.TarMastery;
        public override string name => "Aphelian Secret";
        public override string desc => "Drain health from nearby enemies while grounded and charging.";
        public override string iconName => "texGreatswordIcon";
    }
}