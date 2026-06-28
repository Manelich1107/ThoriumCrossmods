using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity;

namespace ThoriumMod.Items.Granite;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GraniteChestGuard : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AncientObsidianChestGuard>();
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 90, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.defense = 11;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GraniteEnergyCore>(), 20);
		obj.AddTile(16);
		obj.Register();
	}
}
