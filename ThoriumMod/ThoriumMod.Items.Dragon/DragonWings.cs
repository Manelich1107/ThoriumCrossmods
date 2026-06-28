using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dragon;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DragonWings : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Sets.Stats[((ModItem)this).Item.wingSlot] = new WingStats(100, 6.25f, 1f, false, -1f, 1f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(575, 20);
		obj.AddIngredient(ModContent.ItemType<GreenDragonScale>(), 15);
		obj.AddTile(134);
		obj.Register();
	}
}
