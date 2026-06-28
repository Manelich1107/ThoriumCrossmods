using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class MarineChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<MarineChest>();

	public override int PlaceStyle => 3;
}
