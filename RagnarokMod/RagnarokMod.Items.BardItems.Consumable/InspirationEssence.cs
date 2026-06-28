using CalamityMod.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;

namespace RagnarokMod.Items.BardItems.Consumable;

public class InspirationEssence : InspirationConsumableBase
{
	public override int InspirationBase => 40;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<InspirationGem>();
		((InspirationConsumableBase)this).SetStaticDefaults();
	}

	public override void SetBardDefaults()
	{
		((InspirationConsumableBase)this).SetBardDefaults();
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPurpleBuyPrice;
		((ModItem)this).Item.rare = 11;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<OceanEssence>(), 1);
		recipe.AddIngredient(ModContent.ItemType<DeathEssence>(), 1);
		recipe.AddIngredient(ModContent.ItemType<InfernoEssence>(), 1);
		recipe.AddIngredient(ModContent.ItemType<InspirationFragment>(), 1);
		recipe.AddTile(412);
		recipe.Register();
	}
}
