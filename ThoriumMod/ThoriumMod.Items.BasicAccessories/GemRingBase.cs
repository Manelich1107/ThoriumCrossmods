using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

public abstract class GemRingBase : ThoriumItem
{
	public virtual int StatIncrease => 1;

	public virtual int PrimaryIngredientType => 0;

	public override LocalizedText Tooltip
	{
		get
		{
			if (StatIncrease <= 0)
			{
				return ((ModItem)this).Tooltip;
			}
			return ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { StatIncrease });
		}
	}

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddRecipeGroup(RecipeGroupID.IronBar, 1);
		if (PrimaryIngredientType > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, 1);
			recipe.AddIngredient(75, 1);
			recipe.AddTile(16);
			recipe.Register();
			return;
		}
		throw new Exception("PrimaryIngredientType does not have a proper value!");
	}
}
