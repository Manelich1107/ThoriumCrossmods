using System;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public abstract class HangingPotItemBase : ModItem
{
	public virtual int PrimaryIngredientType => 0;

	public virtual int PrimaryIngredientAmount => 1;

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureHangingPot>(), 0);
		((Entity)((ModItem)this).Item).width = 12;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(4858, 1);
		if (PrimaryIngredientType > 0 && PrimaryIngredientAmount > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, PrimaryIngredientAmount);
			recipe.Register();
			return;
		}
		throw new Exception("PrimaryIngredientType or PrimaryIngredientAmount do not have proper values!");
	}
}
