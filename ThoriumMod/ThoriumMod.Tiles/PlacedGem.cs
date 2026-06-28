using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class PlacedGem : ModTile
{
	public const int StyleCount = 2;

	public override void SetStaticDefaults()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileObsidianKill[((ModBlockType)this).Type] = true;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 500;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 119;
		((ModTile)this).AddMapEntry(new Color(255, 147, 255), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Misc.Opal>()).DisplayName);
		((ModTile)this).AddMapEntry(new Color(0, 234, 234), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Misc.Aquamarine>()).DisplayName);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), Array.Empty<int>());
	}

	public override ushort GetMapOption(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return (ushort)Math.Min(((Tile)(ref val)).TileFrameX / 18, 1);
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref val)).TileFrameX / 18;
		int dropItem = TileLoader.GetItemDropFromTypeAndStyle((int)((ModBlockType)this).Type, style);
		yield return new Item(dropItem, 1, 0);
	}

	public override bool CreateDust(int i, int j, ref int type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int num = ((Tile)(ref val)).TileFrameX / 18;
		if (num != 0 && (uint)(num - 1) <= 1u)
		{
			type = 252;
		}
		return true;
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(i, j);
		Tile topTile = Framing.GetTileSafely(i, j - 1);
		Tile bottomTile = Framing.GetTileSafely(i, j + 1);
		Tile leftTile = Framing.GetTileSafely(i - 1, j);
		Tile rightTile = Framing.GetTileSafely(i + 1, j);
		int topType = -1;
		int bottomType = -1;
		int leftType = -1;
		int rightType = -1;
		if (((Tile)(ref topTile)).HasTile && !((Tile)(ref topTile)).BottomSlope)
		{
			bottomType = ((Tile)(ref topTile)).TileType;
		}
		if (((Tile)(ref bottomTile)).HasTile && !((Tile)(ref bottomTile)).IsHalfBlock && !((Tile)(ref bottomTile)).TopSlope)
		{
			topType = ((Tile)(ref bottomTile)).TileType;
		}
		if (((Tile)(ref leftTile)).HasTile)
		{
			leftType = ((Tile)(ref leftTile)).TileType;
		}
		if (((Tile)(ref rightTile)).HasTile)
		{
			rightType = ((Tile)(ref rightTile)).TileType;
		}
		int variation = WorldGen.genRand.Next(3) * 18;
		if (topType >= 0 && Main.tileSolid[topType] && !Main.tileSolidTop[topType])
		{
			if (((Tile)(ref tile)).TileFrameY <= 0 || ((Tile)(ref tile)).TileFrameY > 36)
			{
				((Tile)(ref tile)).TileFrameY = (short)variation;
			}
		}
		else if (leftType >= 0 && Main.tileSolid[leftType] && !Main.tileSolidTop[leftType])
		{
			if (((Tile)(ref tile)).TileFrameY < 108 || ((Tile)(ref tile)).TileFrameY > 54)
			{
				((Tile)(ref tile)).TileFrameY = (short)(108 + variation);
			}
		}
		else if (rightType >= 0 && Main.tileSolid[rightType] && !Main.tileSolidTop[rightType])
		{
			if (((Tile)(ref tile)).TileFrameY < 162 || ((Tile)(ref tile)).TileFrameY > 198)
			{
				((Tile)(ref tile)).TileFrameY = (short)(162 + variation);
			}
		}
		else if (bottomType >= 0 && Main.tileSolid[bottomType] && !Main.tileSolidTop[bottomType])
		{
			if (((Tile)(ref tile)).TileFrameY < 54 || ((Tile)(ref tile)).TileFrameY > 90)
			{
				((Tile)(ref tile)).TileFrameY = (short)(54 + variation);
			}
		}
		else
		{
			WorldGen.KillTile(i, j, false, false, false);
		}
		return true;
	}

	public override bool CanPlace(int i, int j)
	{
		if (!WorldGen.SolidTile(i - 1, j, false) && !WorldGen.SolidTile(i + 1, j, false) && !WorldGen.SolidTile(i, j - 1, false))
		{
			return WorldGen.SolidTile(i, j + 1, false);
		}
		return true;
	}

	public override void PlaceInWorld(int i, int j, Item item)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		((Tile)(ref val)).TileFrameX = (short)(item.placeStyle * 18);
		NetMessage.SendTileSquare(-1, i, j, 1, (TileChangeType)0);
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref val)).TileFrameY / 18 < 3)
		{
			offsetY = 2;
		}
	}
}
