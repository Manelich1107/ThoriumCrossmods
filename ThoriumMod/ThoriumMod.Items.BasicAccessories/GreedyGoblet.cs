using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

public class GreedyGoblet : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.goldRing = true;
		player.hasLuckyCoin = true;
		player.hasLuck_LuckyCoin = true;
		player.discountEquipped = true;
		player.discountAvailable = true;
		player.GetThoriumPlayer().accGlitteringChalice = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3035, 1);
		obj.AddIngredient(ModContent.ItemType<GlitteringChalice>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
