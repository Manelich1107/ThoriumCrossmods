using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class ThoriumChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<ThoriumChest>();

	public override int PlaceStyle => 5;
}
