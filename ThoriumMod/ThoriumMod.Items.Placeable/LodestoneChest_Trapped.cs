using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class LodestoneChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<LodestoneChest>();

	public override int PlaceStyle => 10;
}
