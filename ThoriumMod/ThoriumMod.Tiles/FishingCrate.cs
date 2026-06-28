using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "StrangeCrate" })]
public class FishingCrate : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolidTop[((ModBlockType)this).Type] = true;
		Main.tileTable[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(160, 120, 92), (LocalizedText)null);
		((ModBlockType)this).DustType = -1;
	}
}
