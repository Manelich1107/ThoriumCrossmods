using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SnowySapling : TreeSaplingTileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<SnowyAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 191;
	}
}
