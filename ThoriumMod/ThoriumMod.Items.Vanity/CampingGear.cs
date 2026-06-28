using System;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CampingGear : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.vanity = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		if (Math.Abs(((Entity)player).velocity.X) <= 0.005f && Math.Abs(((Entity)player).velocity.Y) <= 0.005f)
		{
			player.lifeRegen++;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(259, 6);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 10);
		obj.AddTile(86);
		obj.Register();
	}
}
