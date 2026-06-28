using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class HandheldRocket : ThoriumItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetDefaults()
	{
		base.isThrower = true;
		base.isThrowerNon = true;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 13;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.damage = 63;
		((ModItem)this).Item.knockBack = 2.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.HandheldRocket>();
		((ModItem)this).Item.shootSpeed = 16f;
	}
}
