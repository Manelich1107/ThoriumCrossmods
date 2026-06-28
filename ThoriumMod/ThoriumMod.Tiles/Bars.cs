using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class Bars : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Main.tileShine[((ModBlockType)this).Type] = 1100;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileSolidTop[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
		TileObjectData.newTile.StyleWrapLimit = 111;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(200, 200, 200), Language.GetText("MapObject.MetalBar"));
	}

	public override bool CreateDust(int i, int j, ref int type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		switch (((Tile)(ref val)).TileFrameX / 18)
		{
		case 0:
			type = 15;
			break;
		case 2:
			type = 59;
			break;
		case 3:
			type = 1;
			break;
		case 4:
			type = 9;
			break;
		case 5:
			type = 62;
			break;
		case 6:
			type = 173;
			break;
		case 7:
			type = 172;
			break;
		case 8:
			type = 32;
			break;
		default:
			return false;
		case 1:
		case 9:
			break;
		}
		return true;
	}

	public override bool CanDrop(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref val)).TileFrameX / 18;
		if (style == 1 || style == 9)
		{
			return false;
		}
		return true;
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		if (!WorldGen.SolidTileAllowBottomSlope(i, j + 1))
		{
			WorldGen.KillTile(i, j, false, false, false);
		}
		return true;
	}
}
