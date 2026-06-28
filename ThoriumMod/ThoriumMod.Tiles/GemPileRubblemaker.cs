using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class GemPileRubblemaker : GemPileBase
{
	public override void SafeSetStaticDefaults()
	{
		int itemType = ModContent.ItemType<global::ThoriumMod.Items.Misc.Opal>();
		int style = 0;
		FlexibleTileWand.RubblePlacementMedium.AddVariations(itemType, (int)((ModBlockType)this).Type, new int[1] { style });
		((ModTile)this).RegisterItemDrop(itemType, new int[1] { style });
		itemType = ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>();
		style = 1;
		FlexibleTileWand.RubblePlacementMedium.AddVariations(itemType, (int)((ModBlockType)this).Type, new int[1] { style });
		((ModTile)this).RegisterItemDrop(itemType, new int[1] { style });
	}
}
