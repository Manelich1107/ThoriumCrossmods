using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class NagaChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<NagaChest>();

	public override int PlaceStyle => 15;
}
