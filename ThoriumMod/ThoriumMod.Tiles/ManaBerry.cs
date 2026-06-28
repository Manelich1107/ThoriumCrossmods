using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Consumable;

namespace ThoriumMod.Tiles;

public class ManaBerry : ModTile
{
	public static short GrowthSize = 18;

	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileCut[((ModBlockType)this).Type] = true;
		Main.tileNoFail[((ModBlockType)this).Type] = true;
		Sets.SwaysInWindBasic[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 47;
		TileObjectData.newTile.CopyFrom(TileObjectData.StyleAlch);
		TileObjectData.newTile.AnchorValidTiles = new int[1] { 109 };
		TileObjectData.newTile.AnchorAlternateTiles = new int[2] { 78, 380 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		if (i % 2 == 1)
		{
			spriteEffects = (SpriteEffects)1;
		}
	}

	public override bool IsTileSpelunkable(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return ((Tile)(ref val)).TileFrameX / GrowthSize == 2;
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref val)).TileFrameX / GrowthSize == 2)
		{
			yield return new Item(ModContent.ItemType<global::ThoriumMod.Items.Consumable.ManaBerry>(), 1, 0);
		}
	}

	public override void RandomUpdate(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		short tileFrameX = ((Tile)(ref tile)).TileFrameX;
		if (((Tile)(ref tile)).TileFrameX == 0)
		{
			((Tile)(ref tile)).TileFrameX += GrowthSize;
		}
		else if (((Tile)(ref tile)).TileFrameX == GrowthSize)
		{
			((Tile)(ref tile)).TileFrameX += GrowthSize;
		}
		if (tileFrameX != ((Tile)(ref tile)).TileFrameX && Main.netMode != 0)
		{
			NetMessage.SendTileSquare(-1, i, j, 1, (TileChangeType)0);
		}
	}
}
