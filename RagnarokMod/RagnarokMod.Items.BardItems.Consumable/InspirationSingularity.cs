using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;

namespace RagnarokMod.Items.BardItems.Consumable;

public class InspirationSingularity : InspirationConsumableBase
{
	public override int InspirationBase => 50;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<InspirationGem>();
		((InspirationConsumableBase)this).SetStaticDefaults();
	}

	public override void SetBardDefaults()
	{
		((InspirationConsumableBase)this).SetBardDefaults();
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CalamityRed>();
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<AshesofAnnihilation>(), 10);
		recipe.AddIngredient(ModContent.ItemType<InspirationEssence>(), 1);
		recipe.AddTile(ModContent.TileType<DraedonsForge>());
		recipe.Register();
	}
}
