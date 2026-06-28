using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class LivingMahoganyChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<LivingMahoganyChest>();

	public override int PlaceStyle => 19;
}
