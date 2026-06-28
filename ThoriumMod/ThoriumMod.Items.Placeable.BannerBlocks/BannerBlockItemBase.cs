using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public abstract class BannerBlockItemBase : ModItem
{
	public abstract int WallItem { get; }

	public sealed override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 16;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(5);
		obj.AddIngredient(225, 1);
		obj.AddTile(86);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(WallItem, 4);
		obj2.AddTile(18);
		obj2.Register();
	}
}
