using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "EpiphanyShard" })]
public class InspirationCrystalNew : InspirationConsumableBase
{
	public override int InspirationBase => 30;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<InspirationGem>();
		base.SetStaticDefaults();
	}

	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 8;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SolarPebble>(), 5);
		obj.AddIngredient(ModContent.ItemType<InspirationFragment>(), 1);
		obj.AddTile(26);
		obj.Register();
	}
}
