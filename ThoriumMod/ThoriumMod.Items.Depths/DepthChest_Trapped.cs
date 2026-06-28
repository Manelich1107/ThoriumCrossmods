using Terraria.ModLoader;

namespace ThoriumMod.Items.Depths;

public class DepthChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<DepthChest>();

	public override int PlaceStyle => 1;
}
