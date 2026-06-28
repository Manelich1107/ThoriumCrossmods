using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class EvergreenChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<EvergreenChest>();

	public override int PlaceStyle => 17;
}
