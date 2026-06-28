using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class BuildingBlock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileLargeFrames[((ModBlockType)this).Type] = 1;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.ForcedDirtMerging[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 7;
		((ModTile)this).AddMapEntry(new Color(151, 107, 75), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
