using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Items.Placeable;

public class HangingMarineKelp : HangingPotItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<MarineKelp>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 2;
	}
}
