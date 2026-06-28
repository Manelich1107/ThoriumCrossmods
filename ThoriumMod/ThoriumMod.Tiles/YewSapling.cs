using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class YewSapling : TreeSaplingTileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<MarshyAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 207;
	}
}
