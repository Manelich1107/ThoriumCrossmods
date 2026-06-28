using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class OrnateChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<OrnateChest>();

	public override int PlaceStyle => 11;
}
