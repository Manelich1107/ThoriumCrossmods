using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class GingerbreadChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<GingerbreadChest>();

	public override int PlaceStyle => 18;
}
