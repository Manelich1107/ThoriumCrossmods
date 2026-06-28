using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials.Dream;

public class RealitySlasher : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.damage = 170;
		scytheSoulCharge = 3;
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 48;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RealitySlasherPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<InfernoEssence>(), 1);
		obj.AddIngredient(ModContent.ItemType<DeathEssence>(), 1);
		obj.AddIngredient(ModContent.ItemType<OceanEssence>(), 1);
		obj.AddTile(412);
		obj.Register();
	}
}
