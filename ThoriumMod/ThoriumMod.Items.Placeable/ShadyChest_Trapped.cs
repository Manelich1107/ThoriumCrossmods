using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class ShadyChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<ShadyChest>();

	public override int PlaceStyle => 14;
}
