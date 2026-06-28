using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GhostPulseArrow : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 4;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GhostPulseArrowPro>();
		((ModItem)this).Item.shootSpeed = 4f;
		((ModItem)this).Item.ammo = AmmoID.Arrow;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleGhostPulseArrow, ((ModItem)this).Type, 150);
		donatorRecipe.AddIngredient(40, 150);
		donatorRecipe.AddIngredient(1508, 1);
		donatorRecipe.AddTile(18);
		donatorRecipe.Register();
	}
}
