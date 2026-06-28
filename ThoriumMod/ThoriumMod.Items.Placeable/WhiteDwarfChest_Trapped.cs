using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class WhiteDwarfChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<WhiteDwarfChest>();

	public override int PlaceStyle => 21;
}
