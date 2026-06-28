using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Tiles;

public class GrimPedestal : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(119, 101, 125), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Tracker.GrimPedestal>()).DisplayName);
		((ModTile)this).AddMapEntry(new Color(214, 127, 133), ((ModItem)ModContent.GetInstance<GrimPedestalCrimson>()).DisplayName);
		((ModTile)this).AdjTiles = new int[1] { 26 };
	}

	public override ushort GetMapOption(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return (ushort)(((Tile)(ref val)).TileFrameX / 54);
	}

	public override bool CreateDust(int i, int j, ref int type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		switch (((Tile)(ref tile)).TileFrameX / 54)
		{
		case 0:
			type = 53;
			break;
		case 1:
			type = 117;
			break;
		default:
			return true;
		}
		return true;
	}
}
