namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class FireAspect : BaseEnchantment<FireAspect>
    {
        public override string nameToken => EnchantmentCatalog.FireAspect;
        public override string name => "Fire Aspect";
        public override string desc => "Ignite on hit.";
        public override string iconName => "texGreatswordIcon";
    }
}