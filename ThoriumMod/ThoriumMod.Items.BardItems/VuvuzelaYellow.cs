using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class VuvuzelaYellow : VuvuzelaBlue
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<VuvuzelaGreen>();
	}

	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<VuvuzelaYellowPro>();
	}
}
