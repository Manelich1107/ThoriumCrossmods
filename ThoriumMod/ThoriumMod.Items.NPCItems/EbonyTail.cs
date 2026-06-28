using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

public class EbonyTail : FlailItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.knockBack = 5f;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<EbonyTailPro>();
	}
}
