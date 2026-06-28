using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

public abstract class BannerItemBase : SummonerBannerItemBase
{
	public abstract int BannerType { get; }

	public virtual int PrimaryIngredientType => 0;

	public virtual int PrimaryIngredientAmount => 18;

	public virtual bool PrimaryIngredientException => false;

	public sealed override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BannerPro>();
		VerySafeSetDefaults();
	}

	public virtual void VerySafeSetDefaults()
	{
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-8f, -20f);
	}

	public sealed override bool SafeShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		player.ThoriumFindSentryRestingSpot(type, out position);
		Projectile.NewProjectileDirect((IEntitySource)(object)source, position, Vector2.UnitY * -8f, type, damage, knockback, ((Entity)player).whoAmI, (float)BannerType, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		player.UpdateMaxTurrets();
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		if (PrimaryIngredientType > 0 && PrimaryIngredientAmount > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, PrimaryIngredientAmount);
			recipe.AddIngredient(225, 10);
			recipe.AddIngredient(520, 2);
			recipe.AddIngredient(521, 2);
			recipe.AddTile(134);
			recipe.Register();
		}
		else if (!PrimaryIngredientException)
		{
			throw new Exception("PrimaryIngredientType or PrimaryIngredientAmount do not have proper values!");
		}
	}
}
