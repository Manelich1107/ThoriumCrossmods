using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class CutStoneBlock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 4;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(140, 140, 140), (LocalizedText)null);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, ModContent.TileType<CutStoneBlockSlab>());
		CommonStoneMerge(((ModBlockType)this).Type);
	}

	public static void CommonStoneMerge(int type)
	{
		TileHelper.MergeTwoWay(type, 1);
		TileHelper.MergeTwoWay(type, 273);
		TileHelper.MergeTwoWay(type, 38);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
