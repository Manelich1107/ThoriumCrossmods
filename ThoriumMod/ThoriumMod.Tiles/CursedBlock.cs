using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CursedBlock : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<CursedBlockNew>();
}
