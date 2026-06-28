using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Depths;

public class DrenchedDirk : ModItem
{
	public override void SetDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DrenchedPro>();
		((ModItem)this).Item.shootSpeed = 13f;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		float spread = 0.6f;
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double randomAngle = Math.Atan2(velocity.X, velocity.Y) + (double)((Utils.NextFloat(Main.rand) - 0.5f) * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
		velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 10);
		obj.AddIngredient(ModContent.ItemType<DepthScale>(), 6);
		obj.AddTile(16);
		obj.Register();
	}
}
