using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

public class Buisine : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<FlatDamage>(1);
		Empowerments.AddInfo<CriticalStrikeChance>(1);
		Empowerments.AddInfo<AttackSpeed>(1);
		Empowerments.AddInfo<Damage>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 70;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = ThoriumSounds.Trumpet_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BuisinePro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		float spread = 0.25f;
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double num = Math.Atan2(velocity.X, velocity.Y);
		double randomAngle = num + (double)(0.7f * spread);
		double randomAngle2 = num + (double)(0.3f * spread);
		double randomAngle4 = num - (double)(0.3f * spread);
		double randomAngle5 = num - (double)(0.7f * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
		velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), type, (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * 1.25f * randomSpeed * (float)Math.Sin(randomAngle5), baseSpeed * 1.25f * randomSpeed * (float)Math.Cos(randomAngle5), type, (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * 1.25f * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * 1.25f * randomSpeed * (float)Math.Cos(randomAngle2), type, (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle4), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle4), type, (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
