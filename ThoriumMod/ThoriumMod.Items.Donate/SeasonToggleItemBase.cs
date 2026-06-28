using System;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public abstract class SeasonToggleItemBase : ThoriumItem
{
	public string DeactivateTooltip => "Cannot be deactivated during the real season";

	public virtual int PrimaryIngredientType => 0;

	public virtual int PrimaryIngredientAmount => 25;

	public virtual int CreateTile => -1;

	public abstract Recipe GetRecipe();

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(0);
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.createTile = CreateTile;
	}

	public override void AddRecipes()
	{
		Recipe recipe = GetRecipe();
		if (PrimaryIngredientType > 0 && PrimaryIngredientAmount > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, PrimaryIngredientAmount);
			recipe.AddIngredient(75, 3);
			recipe.AddIngredient(3, 50);
			recipe.AddTile(18);
			recipe.Register();
			return;
		}
		throw new Exception("PrimaryIngredientType or PrimaryIngredientAmount do not have proper values!");
	}
}
