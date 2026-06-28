using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Placeable;

public class LargeCoralVase : ModItem
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.ItemPlaceStyleCycleData[((ModItem)this).Type] = new PlaceStyleCycleData(6, (Player player) => player.GetThoriumPlayer().decorativeCoralCycle, delegate(Player player, int count)
		{
			player.GetThoriumPlayer().decorativeCoralCycle = count;
		});
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.LargeCoralVase>(), 0);
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 0);
		ThoriumPlayer thoriumPlayer = default(ThoriumPlayer);
		if (Main.netMode != 2 && Main.LocalPlayer.TryGetModPlayer<ThoriumPlayer>(ref thoriumPlayer))
		{
			((ModItem)this).Item.placeStyle = thoriumPlayer.decorativeCoralCycle;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(2);
		obj.AddIngredient(133, 6);
		obj.AddIngredient(275, 2);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(2);
		obj2.AddIngredient(133, 6);
		obj2.AddIngredient(275, 2);
		obj2.Register();
	}
}
