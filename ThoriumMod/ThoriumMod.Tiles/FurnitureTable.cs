using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class FurnitureTable : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolidTop[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileTable[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsTable);
		((ModTile)this).AddMapEntry(new Color(191, 142, 111), Language.GetText("MapObject.Table"));
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 14 };
	}
}
