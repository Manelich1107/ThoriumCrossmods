using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;

namespace ThoriumMod.Items.SummonItems;

public class BattleBanner : BannerItemBase
{
	public override int BannerType => 1;

	public override int PrimaryIngredientType => 911;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { BannerDamage.Damage });

	public override void AddRecipes()
	{
		base.AddRecipes();
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(619, 18);
		obj.AddIngredient(225, 10);
		obj.AddIngredient(520, 2);
		obj.AddIngredient(521, 2);
		obj.AddTile(134);
		obj.Register();
	}
}
