using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class MarshyAstroturf : AstroturfTileBase
{
	public override int GrassTileType => ModContent.TileType<MarshyGrass>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 94;
		((ModTile)this).AddMapEntry(new Color(135, 190, 115), (LocalizedText)null);
	}
}
