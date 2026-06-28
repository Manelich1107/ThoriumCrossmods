using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SpookySapling : TreeSaplingTileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<SpookyAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 191;
	}
}
