using Microsoft.Xna.Framework;

namespace ThoriumMod.Tiles.BannerBlocks;

public class YellowBannerBlock : BannerBlockTileBase
{
	public override Color DustColor => new Color(208, 153, 50);

	public override Color MapColor => new Color(189, 134, 40);
}
