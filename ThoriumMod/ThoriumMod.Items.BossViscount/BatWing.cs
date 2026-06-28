using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossViscount;

public class BatWing : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BatWingPro>();
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.damage = 25;
		((ModItem)this).Item.knockBack = 4f;
	}
}
