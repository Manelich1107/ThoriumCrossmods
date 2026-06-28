using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items;

public abstract class TrappedChestItemBase : ModItem
{
	public abstract ModItem ChestItem { get; }

	public abstract int PlaceStyle { get; }

	public override LocalizedText DisplayName => ThoriumLocalization.TrappedChestText.WithFormatArgs(new object[1] { ChestItem.DisplayName });

	public override LocalizedText Tooltip => ThoriumLocalization.EmptyText;

	public override string Texture => ChestItem.Texture;

	public override void SetStaticDefaults()
	{
		Sets.TrapSigned[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<TrappedChests>(), PlaceStyle);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 0);
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ChestItem.Type, 1);
		obj.AddIngredient(530, 10);
		obj.AddTile(283);
		obj.Register();
	}
}
