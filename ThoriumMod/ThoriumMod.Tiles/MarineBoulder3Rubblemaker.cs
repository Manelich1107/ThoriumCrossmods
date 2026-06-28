using System;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

public class MarineBoulder3Rubblemaker : MarineBoulder3Base
{
	public override void SafeSetStaticDefaults()
	{
		int itemType = ModContent.ItemType<MarineBlock>();
		FlexibleTileWand.RubblePlacementLarge.AddVariations(itemType, (int)((ModBlockType)this).Type, new int[1]);
		((ModTile)this).RegisterItemDrop(itemType, Array.Empty<int>());
	}
}
