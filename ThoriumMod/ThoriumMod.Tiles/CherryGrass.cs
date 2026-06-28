using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CherryGrass : Grass1x1TileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<CherryAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 119;
		((ModTile)this).AddMapEntry(new Color(255, 142, 255), (LocalizedText)null);
	}
}
