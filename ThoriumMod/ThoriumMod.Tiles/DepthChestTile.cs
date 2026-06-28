using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

public class DepthChestTile : ChestTileBase
{
	public override int PlacedItemType => ModContent.ItemType<DepthChest>();

	public override Color MapColor => new Color(58, 177, 236);

	public override void SafeSetStaticDefaults()
	{
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 1200;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 575;
		((ModBlockType)this).DustType = 37;
	}
}
