using System;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class LargeCoralRubblemaker : LargeCoralBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ModTile)this).AddMapEntry(LargeCoralBase.MapColor, (LocalizedText)null);
		int itemType = 275;
		int[] styles = new int[12];
		for (int i = 0; i < 12; i++)
		{
			styles[i] = i;
		}
		FlexibleTileWand.RubblePlacementMedium.AddVariations(itemType, (int)((ModBlockType)this).Type, styles);
		((ModTile)this).RegisterItemDrop(itemType, Array.Empty<int>());
		TileObjectData.GetTileData((int)((ModBlockType)this).Type, 0, 0).AnchorValidTiles = null;
	}
}
