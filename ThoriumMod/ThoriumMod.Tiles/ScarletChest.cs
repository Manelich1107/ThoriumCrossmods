using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class ScarletChest : ChestTileBase
{
	public override int PlacedItemType => ModContent.ItemType<global::ThoriumMod.Items.Placeable.ScarletChest>();

	public override Color MapColor => new Color(180, 0, 0);

	public override void SafeSetStaticDefaults()
	{
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 600;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 600;
		((ModBlockType)this).DustType = 5;
	}
}
