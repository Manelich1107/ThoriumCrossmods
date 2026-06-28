using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

public class UnderworldBiomeChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<UnderworldBiomeChest>();

	public override int PlaceStyle => 6;
}
