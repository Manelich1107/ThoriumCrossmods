using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;

namespace ThoriumMod.Items.Placeable;

public class HangingManaBerry : HangingPotItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<ManaBerry>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 3;
	}
}
