using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

public class RedHourglass : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RedHourglassPro>();
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.damage = 15;
		((ModItem)this).Item.knockBack = 4f;
	}
}
