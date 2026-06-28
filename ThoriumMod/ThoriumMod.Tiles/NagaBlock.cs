using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class NagaBlock : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<NagaBlockNew>();
}
