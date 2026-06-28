using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class PermafrostChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<PermafrostChest>();

	public override int PlaceStyle => 8;
}
