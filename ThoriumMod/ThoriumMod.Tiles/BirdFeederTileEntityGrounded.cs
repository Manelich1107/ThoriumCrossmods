using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class BirdFeederTileEntityGrounded : BirdFeederTileEntity
{
	public override int TileType => ModContent.TileType<BirdFeederTileGrounded>();
}
