using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.Placeable;

public class HangingStrangeBulb : HangingPotItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<AromaticBulb>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 4;
	}
}
