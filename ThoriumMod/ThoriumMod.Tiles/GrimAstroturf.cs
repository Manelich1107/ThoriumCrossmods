using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class GrimAstroturf : AstroturfTileBase
{
	public override int GrassTileType => ModContent.TileType<GrimGrass>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 148;
		((ModTile)this).AddMapEntry(new Color(95, 70, 55), (LocalizedText)null);
	}
}
