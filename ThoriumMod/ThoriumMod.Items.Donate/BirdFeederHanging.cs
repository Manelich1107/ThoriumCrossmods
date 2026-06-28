using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

public class BirdFeederHanging : BirdFeeder
{
	public override bool IsGrounded => false;

	public override int ConvertToItemType => ModContent.ItemType<BirdFeederGrounded>();

	public override int TileType => ModContent.TileType<BirdFeederTileHanging>();
}
