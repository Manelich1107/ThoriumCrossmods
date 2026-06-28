using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class VuvuzelaRed : VuvuzelaBlue
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<VuvuzelaYellow>();
	}

	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<VuvuzelaRedPro>();
	}
}
