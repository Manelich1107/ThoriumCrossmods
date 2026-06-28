using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class ShootingStarChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<ShootingStarChest>();

	public override int PlaceStyle => 22;
}
