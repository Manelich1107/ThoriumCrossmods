using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SakuraSapling : TreeSaplingTileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<CherryAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 207;
	}
}
