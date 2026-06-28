using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

public class FallingTwilight : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 24;
		scytheSoulCharge = 1;
		((Entity)((ModItem)this).Item).width = 52;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<FallingTwilightPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DownwardSpiral>(), 1);
		obj.AddIngredient(ModContent.ItemType<BoneReaper>(), 1);
		obj.AddIngredient(ModContent.ItemType<BountifulHarvest>(), 1);
		obj.AddIngredient(ModContent.ItemType<MoltenThresher>(), 1);
		obj.AddTile(26);
		obj.Register();
	}
}
