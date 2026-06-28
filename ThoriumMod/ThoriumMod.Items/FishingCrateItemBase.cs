using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items;

public abstract class FishingCrateItemBase : ModItem
{
	public abstract int PlaceStyle { get; }

	public sealed override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 5;
		Sets.IsFishingCrate[((ModItem)this).Item.type] = true;
		SafeSetStaticDefaults();
	}

	/// <summary>
	/// Use this instead of SetStaticDefaults
	/// </summary>
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FishingCrate>(), PlaceStyle);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		SafeSetDefaults();
	}

	/// <summary>
	/// Use this instead of SetDefaults
	/// </summary>
	public virtual void SafeSetDefaults()
	{
	}

	public override void ModifyResearchSorting(ref ItemGroup itemGroup)
	{
		itemGroup = (ItemGroup)60;
	}

	public override bool CanRightClick()
	{
		return true;
	}
}
