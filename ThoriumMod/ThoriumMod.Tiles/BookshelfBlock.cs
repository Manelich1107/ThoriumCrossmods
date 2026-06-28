using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class BookshelfBlock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.ChecksForMerge[((ModBlockType)this).Type] = true;
		Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 7;
		((ModTile)this).AddMapEntry(new Color(152, 107, 72), (LocalizedText)null);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, ModContent.TileType<PotionShelfBlock>());
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, ModContent.TileType<SmoothWood>());
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, ModContent.TileType<EvergreenBlock>());
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, ModContent.TileType<YewWood>());
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 30);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 157);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 159);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 191);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 208);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 253);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 311);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 321);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 322);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
