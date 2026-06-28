using MacroBardHealer.Tiles;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace MacroBardHealer.Items;

public class ApolliumBar : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = Item.CommonMaxStack;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.createTile = ModContent.TileType<global::MacroBardHealer.Tiles.ApolliumBar>();
		((ModItem)this).Item.placeStyle = 0;
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.material = true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<ApolliumOre>(6).AddTile(412)
			.Register();
	}
}
