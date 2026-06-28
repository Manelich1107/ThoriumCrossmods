using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class Omniwrench : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		isThrowerNon = true;
		((ModItem)this).Item.damage = 52;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<OmniwrenchPro>();
		((ModItem)this).Item.shootSpeed = 6.5f;
	}

	public override bool CanUseItem(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleOmniwrench, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(509, 1);
		donatorRecipe.AddIngredient(530, 10);
		donatorRecipe.AddIngredient(527, 2);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
