using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "OnyxGemspark" })]
public class AquamarineGemspark : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<AquamarineGemsparkNew>();
}
