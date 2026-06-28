using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class MarkedGraveTileTrueRubblemaker : MarkedGraveTileTrueBase
{
	public override void SafeSetStaticDefaults()
	{
		int itemType = ModContent.ItemType<SpiritsGrace>();
		FlexibleTileWand.RubblePlacementLarge.AddVariations(itemType, (int)((ModBlockType)this).Type, new int[1]);
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldGen.gen && Main.netMode != 1)
		{
			Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), new Vector2((float)(i * 16), (float)(j * 16)), 16, 16, ModContent.ItemType<SpiritsGrace>(), 1, false, 0, false, false);
		}
	}
}
