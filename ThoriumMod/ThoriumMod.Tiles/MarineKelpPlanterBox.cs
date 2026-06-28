using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class MarineKelpPlanterBox : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileTable[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileSolidTop[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		((ModTile)this).AddMapEntry(new Color(100, 140, 165), (LocalizedText)null);
		((ModBlockType)this).DustType = 37;
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		Tile leftTile = ((Tilemap)(ref Main.tile))[i - 1, j];
		Tile rightTile = ((Tilemap)(ref Main.tile))[i + 1, j];
		List<int> validTypes = new List<int>
		{
			ModContent.TileType<MarineKelpPlanterBox>(),
			380
		};
		if (WorldGen.InWorld(i, j, 5) && leftTile != (ArgumentException)null && rightTile != (ArgumentException)null)
		{
			int rightTileType = -1;
			int leftTileType = -1;
			if (((Tile)(ref leftTile)).HasTile)
			{
				leftTileType = (Main.tileStone[((Tile)(ref leftTile)).TileType] ? 1 : ((Tile)(ref leftTile)).TileType);
			}
			if (((Tile)(ref rightTile)).HasTile)
			{
				rightTileType = (Main.tileStone[((Tile)(ref rightTile)).TileType] ? 1 : ((Tile)(ref rightTile)).TileType);
			}
			if (rightTileType >= 0 && !Main.tileSolid[rightTileType])
			{
				rightTileType = -1;
			}
			if (leftTileType >= 0 && !Main.tileSolid[leftTileType])
			{
				leftTileType = -1;
			}
			Tile val;
			if (validTypes.Contains(leftTileType) && validTypes.Contains(rightTileType))
			{
				val = ((Tilemap)(ref Main.tile))[i, j];
				((Tile)(ref val)).TileFrameX = 18;
			}
			else if (validTypes.Contains(leftTileType) && !validTypes.Contains(rightTileType))
			{
				val = ((Tilemap)(ref Main.tile))[i, j];
				((Tile)(ref val)).TileFrameX = 36;
			}
			else if (!validTypes.Contains(leftTileType) && validTypes.Contains(rightTileType))
			{
				val = ((Tilemap)(ref Main.tile))[i, j];
				((Tile)(ref val)).TileFrameX = 0;
			}
			else
			{
				val = ((Tilemap)(ref Main.tile))[i, j];
				((Tile)(ref val)).TileFrameX = 54;
			}
		}
		return ((ModTile)this).TileFrame(i, j, ref resetFrame, ref noBreak);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 6 : 3);
	}

	public override bool Slope(int i, int j)
	{
		return false;
	}
}
