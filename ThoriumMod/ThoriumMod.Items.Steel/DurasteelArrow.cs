using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Steel;

public class DurasteelArrow : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<SteelArrow>();
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 12;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 16);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.DurasteelArrow>();
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.ammo = AmmoID.Arrow;
	}
}
