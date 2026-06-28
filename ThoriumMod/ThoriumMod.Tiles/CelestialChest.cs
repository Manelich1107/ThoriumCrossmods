using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class CelestialChest : ChestTileBase
{
	public override int PlacedItemType => ModContent.ItemType<global::ThoriumMod.Items.Placeable.CelestialChest>();

	public override Color MapColor => new Color(250, 225, 140);

	public override void SafeSetStaticDefaults()
	{
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 600;
	}
}
