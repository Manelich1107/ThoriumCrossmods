using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Thorium;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "InspirationCrystal" })]
public class InspirationFragment : InspirationConsumableBase
{
	public override bool ShowInspirationRequirementTooltip => false;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<InspirationGem>();
		base.SetStaticDefaults();
	}

	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(75, 1);
		obj.AddIngredient(ModContent.ItemType<ThoriumBar>(), 2);
		obj.AddTile(26);
		obj.Register();
	}
}
