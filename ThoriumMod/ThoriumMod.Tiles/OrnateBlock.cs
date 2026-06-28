using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class OrnateBlock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.GemsparkFramingTypes[((ModBlockType)this).Type] = ((ModBlockType)this).Type;
		((ModBlockType)this).DustType = 38;
		((ModTile)this).AddMapEntry(new Color(145, 95, 115), (LocalizedText)null);
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Framing.SelfFrame8Way(i, j, ((Tilemap)(ref Main.tile))[i, j], resetFrame);
		return false;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
