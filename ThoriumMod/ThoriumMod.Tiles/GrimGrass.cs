using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class GrimGrass : Grass1x1TileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<GrimAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 148;
		((ModTile)this).AddMapEntry(new Color(140, 105, 80), (LocalizedText)null);
	}
}
