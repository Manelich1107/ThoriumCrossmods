using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SnowyAstroturf : AstroturfTileBase
{
	public override int GrassTileType => ModContent.TileType<SnowyGrass>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 30;
		((ModTile)this).AddMapEntry(new Color(230, 230, 230), (LocalizedText)null);
	}
}
