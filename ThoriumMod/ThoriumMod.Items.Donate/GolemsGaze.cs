using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GolemsGaze : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GolemsGazePro>();
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.damage = 80;
		((ModItem)this).Item.knockBack = 4.5f;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleGolemsGaze, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<EyeoftheDestroyer>(), 1);
		donatorRecipe.AddIngredient(1248, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<SolarPebble>(), 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
