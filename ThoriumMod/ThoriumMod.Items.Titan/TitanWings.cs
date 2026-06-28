using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Titan;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TitanWings : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Sets.Stats[((ModItem)this).Item.wingSlot] = new WingStats(160, 7.5f, 1f, false, -1f, 1f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(575, 20);
		obj.AddIngredient(ModContent.ItemType<TitanicBar>(), 15);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
