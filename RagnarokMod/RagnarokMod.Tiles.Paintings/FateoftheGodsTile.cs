using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace RagnarokMod.Tiles.Paintings;

public class FateoftheGodsTile : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.FramesOnKillWall[((ModBlockType)this).Type] = true;
		TileObjectData data = TileObjectData.newTile;
		data.CopyFrom(TileObjectData.Style3x3Wall);
		data.Width = 5;
		data.Height = 5;
		data.Origin = new Point16(2, 2);
		data.CoordinateHeights = new int[5] { 16, 16, 16, 16, 16 };
		data.CoordinateWidth = 16;
		data.CoordinatePadding = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(120, 85, 60), Language.GetText("MapObject.Painting"));
		((ModBlockType)this).DustType = 7;
	}
}
