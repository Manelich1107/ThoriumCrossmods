using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "SplatllingGun" })]
public class ChargedSplasher : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.IsRangedSpecialistWeapon[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 26;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((ModItem)this).Item.crit = 6;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 3;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ChargedSplasherPro>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		int gunType = ModContent.ProjectileType<ChargedSplasherPro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.ai[0] == 1f && projectile.type == gunType)
			{
				projectile.Kill();
			}
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleChargedSplasher, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3350, 1);
		donatorRecipe.AddIngredient(324, 1);
		donatorRecipe.AddIngredient(1344, 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
