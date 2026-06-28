using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Tracker;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MalignantCap : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		return body.type == ModContent.ItemType<MalignantRobe>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<MalignantThread>(), 1);
		obj.AddIngredient(225, 10);
		obj.AddTile(86);
		obj.Register();
	}
}
