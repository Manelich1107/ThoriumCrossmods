using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

public class BoneFlayerTail : FlailItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.crit = 6;
		((Entity)((ModItem)this).Item).width = 52;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BoneFlayerTailPro>();
	}
}
