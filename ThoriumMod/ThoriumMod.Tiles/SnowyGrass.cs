using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SnowyGrass : Grass1x1TileBase
{
	public override int[] FloorTileTypes => new int[1] { ModContent.TileType<SnowyAstroturf>() };

	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		((ModBlockType)this).DustType = 30;
		((ModTile)this).AddMapEntry(new Color(230, 230, 230), (LocalizedText)null);
	}
}
