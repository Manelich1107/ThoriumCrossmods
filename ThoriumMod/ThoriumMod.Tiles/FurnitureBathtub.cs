using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class FurnitureBathtub : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style4x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsTable);
		((ModTile)this).AddMapEntry(new Color(144, 147, 144), Lang.GetItemName(336));
		((ModBlockType)this).DustType = -1;
	}
}
