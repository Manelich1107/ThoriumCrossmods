using Terraria.ModLoader;
using ThoriumMod.Items.SummonItems;

namespace ThoriumMod.Items.Placeable;

public class HangingLivingLeafBush : HangingPotItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<LivingLeaf>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 0;
	}
}
