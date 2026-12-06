namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class Looting : BaseEnchantment<Looting>
    {
        public override string nameToken => EnchantmentCatalog.Looting;
        public override string name => "Looting III";
        public override string desc => "Monsters drop an extra material.";
        public override string iconName => "texGreatswordIcon";
    }
}