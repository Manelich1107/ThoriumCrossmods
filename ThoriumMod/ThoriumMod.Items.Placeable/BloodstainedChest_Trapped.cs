using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class BloodstainedChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<BloodstainedChest>();

	public override int PlaceStyle => 16;
}
