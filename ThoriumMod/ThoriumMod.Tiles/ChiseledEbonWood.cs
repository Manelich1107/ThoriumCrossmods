using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class ChiseledEbonWood : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.ChecksForMerge[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 77;
		((ModTile)this).AddMapEntry(new Color(104, 100, 126), (LocalizedText)null);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 30);
	}

	public override void PostSetupTileMerge()
	{
		TileHelper.InheritMerge(((ModBlockType)this).Type, 157);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
