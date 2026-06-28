using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace ThoriumMod.Items.SummonItems;

public class PiousBanner : BannerItemBase
{
	public override int BannerType => 6;

	public override bool PrimaryIngredientException => true;

	public override void VerySafeSetDefaults()
	{
		((ModItem)this).Item.mana = 15;
		((ModItem)this).Item.rare = 8;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 6);
		obj.AddTile(134);
		obj.Register();
	}
}
