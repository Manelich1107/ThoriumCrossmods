using RagnarokMod.Items.Placeables.Paintings;
using RagnarokMod.Tiles.MusicBoxes;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Placeables.MusicBoxes;

public class MenuMusicBox : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.CanGetPrefixes[((ModItem)this).Type] = false;
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = 576;
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot("RagnarokMod/Sounds/Music/TitleMusic"), ModContent.ItemType<MenuMusicBox>(), ModContent.TileType<MenuMusicBoxTile>(), 0);
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.createTile = ModContent.TileType<MenuMusicBoxTile>();
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(576, 1).AddIngredient<FateoftheGods>(1)
			.AddTile(283)
			.Register();
	}
}
