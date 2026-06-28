using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class DeadwoodSapling : TreeSaplingTileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<GrimAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 22;
	}
}
