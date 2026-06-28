using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class DeadwoodChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<DeadwoodChest>();

	public override int PlaceStyle => 20;
}
