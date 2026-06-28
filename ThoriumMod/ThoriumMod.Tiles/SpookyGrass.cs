using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SpookyGrass : Grass1x1TileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<SpookyAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 189;
		((ModTile)this).AddMapEntry(new Color(255, 214, 40), (LocalizedText)null);
	}
}
