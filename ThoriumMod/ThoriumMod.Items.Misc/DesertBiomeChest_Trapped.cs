using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

public class DesertBiomeChest_Trapped : TrappedChestItemBase
{
	public override ModItem ChestItem => (ModItem)(object)ModContent.GetInstance<DesertBiomeChest>();

	public override int PlaceStyle => 2;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = -1;
	}
}
