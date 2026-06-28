using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class WhiteDwarfChest : ChestTileBase
{
	public override int PlacedItemType => ModContent.ItemType<global::ThoriumMod.Items.Placeable.WhiteDwarfChest>();

	public override Color MapColor => new Color(225, 250, 155);

	public override void SafeSetStaticDefaults()
	{
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 600;
	}
}
