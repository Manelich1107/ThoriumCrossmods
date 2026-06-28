using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class OpalGemsparkOffline : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<OpalGemsparkNewOffline>();
}
