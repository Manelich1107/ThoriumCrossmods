using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Items.Placeable;

public abstract class MarineGemBlockBase : ThoriumItem
{
	public virtual int PrimaryIngredientType => 0;

	public virtual int PrimaryIngredientType2 => ModContent.ItemType<MarineBlock>();

	public sealed override void SetStaticDefaults()
	{
		Sets.DisableAutomaticPlaceableDrop[((ModItem)this).Item.type] = true;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.consumable = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddCondition(Condition.InGraveyard);
		if (PrimaryIngredientType > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, 1);
			recipe.AddIngredient(PrimaryIngredientType2, 1);
			recipe.AddTile(283);
			recipe.Register();
			return;
		}
		throw new Exception("PrimaryIngredientType does not have a proper value!");
	}
}
