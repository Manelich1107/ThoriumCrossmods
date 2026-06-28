using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CherryAstroturf : AstroturfTileBase
{
	public override int GrassTileType => ModContent.TileType<CherryGrass>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 0;
		((ModTile)this).AddMapEntry(new Color(255, 102, 255), (LocalizedText)null);
	}
}
