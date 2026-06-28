using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public abstract class AquaticDepthsGemBase : AquaticDepthsTileBase
{
	public override void SafeSetStaticDefaults()
	{
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 800;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileBlendAll[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		ThoriumCacheHandler.GemStoneTiles.Add(((ModBlockType)this).Type);
		((ModTile)this).MinPick = 65;
		((ModBlockType)this).DustType = 143;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
