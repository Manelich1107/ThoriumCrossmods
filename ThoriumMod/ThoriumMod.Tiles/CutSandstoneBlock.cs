using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class CutSandstoneBlock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 32;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(223, 220, 143), (LocalizedText)null);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, ModContent.TileType<CutSandstoneBlockSlab>());
		CommonSandstoneMerge(((ModBlockType)this).Type);
	}

	public static void CommonSandstoneMerge(int type)
	{
		TileHelper.MergeTwoWay(type, 151);
		TileHelper.MergeTwoWay(type, 274);
		TileHelper.MergeTwoWay(type, 53);
		TileHelper.MergeTwoWay(type, 112);
		TileHelper.MergeTwoWay(type, 116);
		TileHelper.MergeTwoWay(type, 234);
		TileHelper.MergeTwoWay(type, 396);
		TileHelper.MergeTwoWay(type, 403);
		TileHelper.MergeTwoWay(type, 400);
		TileHelper.MergeTwoWay(type, 401);
		TileHelper.MergeTwoWay(type, 397);
		TileHelper.MergeTwoWay(type, 402);
		TileHelper.MergeTwoWay(type, 398);
		TileHelper.MergeTwoWay(type, 399);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
