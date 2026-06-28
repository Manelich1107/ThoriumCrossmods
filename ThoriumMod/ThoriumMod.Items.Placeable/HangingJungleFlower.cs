using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;

namespace ThoriumMod.Items.Placeable;

public class HangingJungleFlower : HangingPotItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<Petal>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 1;
	}
}
