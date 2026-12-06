namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class DivineBlessing : BaseEnchantment<DivineBlessing>
    {
        public override string nameToken => EnchantmentCatalog.DivineBlessing;
        public override string name => "Divine Blessing";
        public override string desc => "Fire sword beams at full health.";
        public override string iconName => "texGreatswordIcon";
    }
}