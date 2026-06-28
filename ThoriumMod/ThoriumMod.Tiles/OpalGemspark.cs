using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class OpalGemspark : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<OpalGemsparkNew>();
}
