using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public abstract class BannerBlockWallItemBase : ModItem
{
	public abstract int BlockItem { get; }

	public sealed override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 400;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(4);
		obj.AddIngredient(BlockItem, 1);
		obj.AddTile(18);
		obj.Register();
	}
}
