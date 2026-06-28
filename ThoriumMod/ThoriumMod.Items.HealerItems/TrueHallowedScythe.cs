using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

public class TrueHallowedScythe : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 46;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 58;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TrueHallowedScythePro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HallowedScythe>(), 1);
		obj.AddIngredient(ModContent.ItemType<BrokenHeroFragment>(), 2);
		obj.AddTile(134);
		obj.Register();
	}
}
