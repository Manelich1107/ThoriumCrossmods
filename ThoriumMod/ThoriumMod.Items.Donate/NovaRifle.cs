using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class NovaRifle : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 400;
		((ModItem)this).Item.crit = 25;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 42;
		((ModItem)this).Item.useAnimation = 42;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item40;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		if (type == 14)
		{
			type = 242;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 1.35f, velocity.Y * 1.35f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<NovaRiflePro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-12f, 0f);
	}

	public override void HoldItem(Player player)
	{
		player.scope = true;
		if (!player.setVortex)
		{
			player.shroomiteStealth = true;
			player.stealth = 0.25f;
			player.stealthTimer = 10;
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleNovaRifle, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1254, 1);
		donatorRecipe.AddIngredient(1858, 1);
		donatorRecipe.AddIngredient(3261, 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
