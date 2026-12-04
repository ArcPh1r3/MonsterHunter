namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class RockSteady : BaseEnchantment<RockSteady>
    {
        public override string nameToken => EnchantmentCatalog.RockSteady;
        public override string name => "Rock Steady";
        public override string desc => "Stun nearby enemies while grounded and charging.";
        public override string iconName => "texGreatswordIcon";
    }
}