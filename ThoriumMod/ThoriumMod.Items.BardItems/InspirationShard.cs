using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "RevelationShard" })]
public class InspirationShard : InspirationConsumableBase
{
	public override int InspirationBase => 20;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<InspirationGem>();
		base.SetStaticDefaults();
	}

	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(520, 1);
		obj.AddIngredient(521, 1);
		obj.AddIngredient(ModContent.ItemType<InspirationFragment>(), 1);
		obj.AddTile(26);
		obj.Register();
	}
}
