using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class MarineGrass3 : MarineGrass1
{
	public override int[] AnchorAlternateTiles => new int[3]
	{
		ModContent.TileType<MarineRockBare>(),
		ModContent.TileType<LeakyMarineBlock>(),
		380
	};
}
