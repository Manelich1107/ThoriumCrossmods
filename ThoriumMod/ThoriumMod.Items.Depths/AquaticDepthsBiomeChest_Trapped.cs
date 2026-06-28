using Terraria.ModLoader;

namespace ThoriumMod.Items.Depths;

public class AquaticDepthsBiomeChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<AquaticDepthsBiomeChest>();

	public override int PlaceStyle => 0;
}
