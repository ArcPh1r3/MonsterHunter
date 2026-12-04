namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class Fortify : BaseEnchantment<Fortify>
    {
        public override string nameToken => EnchantmentCatalog.Fortify;
        public override string name => "Fortify";
        public override string desc => "Automatically consume Grit to heal at low health.";
        public override string iconName => "texGreatswordIcon";
    }
}