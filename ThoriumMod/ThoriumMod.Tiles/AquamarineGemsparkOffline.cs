using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "OnyxGemsparkOffline" })]
public class AquamarineGemsparkOffline : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<AquamarineGemsparkNewOffline>();
}
