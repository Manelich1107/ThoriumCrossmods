using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class ProcessedMahogany : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.ChecksForMerge[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 78;
		((ModTile)this).AddMapEntry(new Color(145, 81, 85), (LocalizedText)null);
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, 30);
	}

	public override void PostSetupTileMerge()
	{
		TileHelper.InheritMerge(((ModBlockType)this).Type, 158);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
