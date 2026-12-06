namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class Agile : BaseEnchantment<Agile>
    {
        public override string nameToken => EnchantmentCatalog.Agile;
        public override string name => "Fleet Feet";
        public override string desc => "Sprint while attacking.";
        public override string iconName => "texGreatswordIcon";
    }
}