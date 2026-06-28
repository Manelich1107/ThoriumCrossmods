using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FragrantCorsage : ThoriumItem
{
	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.lifeRegenTime += (float)(int)((float)player.GetThoriumPlayer().healBonus * 0.5f);
		player.lifeRegen += player.GetThoriumPlayer().healBonus / 2;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleFragrantCorsage, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(210, 2);
		donatorRecipe.AddIngredient(ModContent.ItemType<Petal>(), 10);
		donatorRecipe.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		donatorRecipe.Register();
	}
}
