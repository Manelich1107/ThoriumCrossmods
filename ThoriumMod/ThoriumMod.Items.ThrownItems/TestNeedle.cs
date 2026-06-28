using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class TestNeedle : NeedleItemBase
{
	public override void SetStaticDefaults()
	{
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 6;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TestNeedlePro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}
}
