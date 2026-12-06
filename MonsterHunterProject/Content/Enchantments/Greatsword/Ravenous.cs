namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class Ravenous : BaseEnchantment<Ravenous>
    {
        public override string nameToken => EnchantmentCatalog.Ravenous;
        public override string name => "Ravenous";
        public override string desc => "Grit healing is instant rather than over time.";
        public override string iconName => "texGreatswordIcon";
    }
}