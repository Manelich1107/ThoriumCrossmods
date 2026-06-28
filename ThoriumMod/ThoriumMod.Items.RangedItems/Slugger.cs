using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.RangedItems;

public class Slugger : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item14;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public static Vector2[] randomSpread(Vector2 velocity, int angle, int num)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] posArray = (Vector2[])(object)new Vector2[num];
		float spread = (float)((double)angle * 0.0174532925);
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double baseAngle = Math.Atan2(velocity.X, velocity.Y);
		for (int i = 0; i < num; i++)
		{
			double randomAngle = baseAngle + (double)((Utils.NextFloat(Main.rand) - 0.5f) * spread);
			posArray[i] = new Vector2(baseSpeed * (float)Math.Sin(randomAngle), baseSpeed * (float)Math.Cos(randomAngle));
		}
		return posArray;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] speeds = randomSpread(velocity, 8, 6);
		for (int i = 0; i < 3; i++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, speeds[i].X, speeds[i].Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		((Entity)player).velocity.X += (float)((Entity)player).direction * -3.75f;
		NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y + (float)(((Entity)player).direction * 4), (float)((Entity)player).direction, 0f, ModContent.ProjectileType<SluggerCloud>(), 0, knockback, Main.myPlayer, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 14);
		obj.AddIngredient(154, 20);
		obj.AddTile(16);
		obj.Register();
	}
}
