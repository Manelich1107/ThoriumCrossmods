using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class MarshyGrass : Grass1x1TileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<MarshyAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 94;
		((ModTile)this).AddMapEntry(new Color(125, 180, 185), (LocalizedText)null);
	}
}
