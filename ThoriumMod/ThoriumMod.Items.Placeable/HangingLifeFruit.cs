using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class HangingLifeFruit : HangingPotItemBase
{
	public override int PrimaryIngredientType => 1291;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 5;
	}
}
