using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class BirdFeederTileEntityHanging : BirdFeederTileEntity
{
	public override int TileType => ModContent.TileType<BirdFeederTileHanging>();
}
