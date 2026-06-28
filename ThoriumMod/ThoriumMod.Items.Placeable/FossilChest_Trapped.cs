using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class FossilChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<FossilChest>();

	public override int PlaceStyle => 20;
}
