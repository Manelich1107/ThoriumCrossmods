using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class DeadwoodChest : ChestTileBase
{
	public override int PlacedItemType => ModContent.ItemType<global::ThoriumMod.Items.Placeable.DeadwoodChest>();

	public override void SafeSetStaticDefaults()
	{
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 575;
		((ModBlockType)this).DustType = 22;
	}
}
