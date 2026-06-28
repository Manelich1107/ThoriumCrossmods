using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Tracker;

public class GrimPedestalCrimson : GrimPedestal
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<GrimPedestal>();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModItem)this).Item.placeStyle = 1;
	}
}
