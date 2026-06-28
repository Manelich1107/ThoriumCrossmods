using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SpookyAstroturf : AstroturfTileBase
{
	public override int GrassTileType => ModContent.TileType<SpookyGrass>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 189;
		((ModTile)this).AddMapEntry(new Color(255, 174, 0), (LocalizedText)null);
	}
}
