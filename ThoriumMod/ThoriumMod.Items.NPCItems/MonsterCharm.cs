using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

public class MonsterCharm : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accGiantShellSpine = true;
		thoriumPlayer.accSalamanderEye = true;
		thoriumPlayer.accCrawdadClaw = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GiantShellSpine>(), 1);
		obj.AddIngredient(ModContent.ItemType<SalamanderEye>(), 1);
		obj.AddIngredient(ModContent.ItemType<CrawdadClaw>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
