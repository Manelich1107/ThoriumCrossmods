using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class ScarletChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<ScarletChest>();

	public override int PlaceStyle => 4;
}
