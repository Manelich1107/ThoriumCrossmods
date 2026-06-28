using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CursedBlockNew : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileLargeFrames[((ModBlockType)this).Type] = 2;
		Sets.GemsparkFramingTypes[((ModBlockType)this).Type] = ((ModBlockType)this).Type;
		Sets.BlockMergesWithMergeAllBlockOverride[((ModBlockType)this).Type] = false;
		((ModBlockType)this).DustType = 95;
		((ModTile)this).AddMapEntry(new Color(240, 200, 200), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Framing.SelfFrame8Way(i, j, ((Tilemap)(ref Main.tile))[i, j], resetFrame);
		return false;
	}
}
