using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class GingerbreadBlock : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<GingerbreadBlockNew>();
}
