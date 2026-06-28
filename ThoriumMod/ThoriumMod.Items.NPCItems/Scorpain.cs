using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

public class Scorpain : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3278);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ScorpainPro>();
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 17, 0);
		((ModItem)this).Item.damage = 13;
		((ModItem)this).Item.knockBack = 4f;
	}
}
