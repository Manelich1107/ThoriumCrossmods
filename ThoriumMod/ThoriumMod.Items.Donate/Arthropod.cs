using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class Arthropod : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ArthropodPro>();
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.knockBack = 4f;
	}
}
