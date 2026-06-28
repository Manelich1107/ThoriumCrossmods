using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class ValadiumChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<ValadiumChest>();

	public override int PlaceStyle => 12;
}
