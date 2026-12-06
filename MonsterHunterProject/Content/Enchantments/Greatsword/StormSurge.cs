namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class StormSurge : BaseEnchantment<StormSurge>
    {
        public override string nameToken => EnchantmentCatalog.StormSurge;
        public override string name => "Storm Surge";
        public override string desc => "Fully charged slashes fire a wave of lightning.";
        public override string iconName => "texGreatswordIcon";
    }
}