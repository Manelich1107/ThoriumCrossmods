using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class SugarCookieBlockNew : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileLargeFrames[((ModBlockType)this).Type] = 2;
		Sets.GemsparkFramingTypes[((ModBlockType)this).Type] = ((ModBlockType)this).Type;
		Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 210;
		((ModTile)this).AddMapEntry(new Color(240, 220, 200), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.SugarCookieBlock>()).DisplayName);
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
