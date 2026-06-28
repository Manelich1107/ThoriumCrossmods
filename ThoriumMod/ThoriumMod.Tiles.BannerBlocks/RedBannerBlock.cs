using Microsoft.Xna.Framework;

namespace ThoriumMod.Tiles.BannerBlocks;

public class RedBannerBlock : BannerBlockTileBase
{
	public override Color DustColor => new Color(225, 52, 52);

	public override Color MapColor => new Color(200, 45, 54);
}
