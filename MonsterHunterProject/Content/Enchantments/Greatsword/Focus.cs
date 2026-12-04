namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class Focus1 : BaseEnchantment<Focus1>
    {
        public override string nameToken => EnchantmentCatalog.Focus1;
        public override string name => "Focus I";
        public override string desc => "Increases charge speed.";
        public override string iconName => "texGreatswordIcon";
    }
    public class Focus2 : BaseEnchantment<Focus2>
    {
        public override string nameToken => EnchantmentCatalog.Focus2;
        public override string name => "Focus II";
        public override string desc => "Increases charge speed even further.";
        public override string iconName => "texGreatswordIcon";
    }
    public class Focus3 : BaseEnchantment<Focus3>
    {
        public override string nameToken => EnchantmentCatalog.Focus3;
        public override string name => "Focus III";
        public override string desc => "Dramatically increases charge speed.";
        public override string iconName => "texGreatswordIcon";
    }
}