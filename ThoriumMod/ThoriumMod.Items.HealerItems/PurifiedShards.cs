using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "PurityShards" })]
public class PurifiedShards : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 10);
		((ModItem)this).Item.rare = 1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<UnholyShards>(), 2);
		obj.AddCondition(Condition.NearWater);
		obj.Register();
	}
}
