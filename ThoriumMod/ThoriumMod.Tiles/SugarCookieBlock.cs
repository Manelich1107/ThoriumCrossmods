using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SugarCookieBlock : FrameImportantLegacyPlaceholderTileBase
{
	public override int ConvertToType => ModContent.TileType<SugarCookieBlockNew>();
}
