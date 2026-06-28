using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.SummonItems;

namespace ThoriumMod.Tiles;

public class LivingLeafBushRubblemaker : LivingLeafBushBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ModTile)this).AddMapEntry(LivingLeafBushBase.MapColor, (LocalizedText)null);
		int itemType = ModContent.ItemType<LivingLeaf>();
		int[] styles = new int[6];
		for (int i = 0; i < 6; i++)
		{
			styles[i] = i;
		}
		FlexibleTileWand.RubblePlacementMedium.AddVariations(itemType, (int)((ModBlockType)this).Type, styles);
		((ModTile)this).RegisterItemDrop(itemType, styles);
		itemType = ModContent.ItemType<LivingWoodSap>();
		int[] stylesSpecial = new int[3];
		for (int j = 0; j < 3; j++)
		{
			stylesSpecial[j] = j + 6;
		}
		FlexibleTileWand.RubblePlacementMedium.AddVariations(itemType, (int)((ModBlockType)this).Type, stylesSpecial);
		((ModTile)this).RegisterItemDrop(itemType, stylesSpecial);
		TileObjectData.GetTileData((int)((ModBlockType)this).Type, 0, 0).AnchorValidTiles = null;
	}
}
