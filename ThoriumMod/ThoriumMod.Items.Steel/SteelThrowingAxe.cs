using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.Steel;

[LegacyName(new string[] { "SteelBattleAxe" })]
public class SteelThrowingAxe : ThrowingAxeItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 14;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 5);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SteelThrowingAxePro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}
}
