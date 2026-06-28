using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.ArcaneArmor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FlightBoots : ThoriumItem
{
	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.defense = 5;
	}

	public override void UpdateEquip(Player player)
	{
		player.moveSpeed += 0.1f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(320, 6);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
