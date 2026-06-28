using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

public class MorningDew : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 35;
		healType = HealType.Ally;
		healAmount = 0;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 75, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MorningDewPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1006, 10);
		obj.AddIngredient(ModContent.ItemType<BioMatter>(), 2);
		obj.AddTile(134);
		obj.Register();
	}
}
