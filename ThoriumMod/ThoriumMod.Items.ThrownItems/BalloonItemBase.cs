using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public abstract class BalloonItemBase : ThoriumItem
{
	public string DefaultTooltip => "Right click to toss a weak dart, which can pop the balloon and release its contents";

	public virtual int ShootType => 0;

	public virtual int PrimaryIngredientType => 0;

	public virtual int PrimaryIngredientAmount => 3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.reuseDelay = 0;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ShootType;
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override bool ConsumeItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return false;
		}
		return ((ModItem)this).ConsumeItem(player);
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.reuseDelay = 10;
		}
		else
		{
			((ModItem)this).Item.reuseDelay = 0;
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 1.15f, velocity.Y * 1.15f, ModContent.ProjectileType<ThrowingDartPro>(), (int)((float)damage * 0.25f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(100);
		recipe.AddIngredient(ModContent.ItemType<BenignBalloon>(), 1);
		if (PrimaryIngredientType > 0 && PrimaryIngredientAmount > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, PrimaryIngredientAmount);
			recipe.AddTile(134);
			recipe.Register();
			return;
		}
		throw new Exception("PrimaryIngredientType or PrimaryIngredientAmount do not have proper values!");
	}
}
