using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class CelestialChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<CelestialChest>();

	public override int PlaceStyle => 23;
}
