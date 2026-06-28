using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

public class BirdFeederGrounded : BirdFeeder
{
	public override bool IsGrounded => true;

	public override int ConvertToItemType => ModContent.ItemType<BirdFeederHanging>();

	public override int TileType => ModContent.TileType<BirdFeederTileGrounded>();
}
