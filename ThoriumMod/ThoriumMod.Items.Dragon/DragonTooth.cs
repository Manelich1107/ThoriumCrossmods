using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Spawn;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Dragon;

public class DragonTooth : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 36;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.crit = 6;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DummyPro>();
		((ModItem)this).Item.shootSpeed = 3f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return player.GetThoriumPlayer().dragonToothCharge > 0;
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 3f;
	}

	public override void UseAnimation(Player player)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item34;
			((ModItem)this).Item.useStyle = 5;
			Item.staff[((ModItem)this).Item.type] = true;
			((ModItem)this).Item.noMelee = true;
		}
		else
		{
			((ModItem)this).Item.UseSound = SoundID.Item1;
			((ModItem)this).Item.useStyle = 1;
			Item.staff[((ModItem)this).Item.type] = false;
			((ModItem)this).Item.noMelee = false;
		}
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(39, 90, false);
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (hit.Crit && thoriumPlayer.dragonToothCharge < 5)
		{
			thoriumPlayer.dragonToothCharge++;
			float num102 = 40f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(50f, 60f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, 75, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.75f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)player).Center + vector12;
				Main.dust[num104].velocity = -1f * (((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 4f);
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (thoriumPlayer.dragonToothCharge > 0)
			{
				damage = (int)((float)damage * (1f + (float)thoriumPlayer.dragonToothCharge * 0.05f));
				float speedIncrease = 1f + (float)thoriumPlayer.dragonToothCharge * 0.2f;
				int proj = Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, velocity * speedIncrease, ModContent.ProjectileType<DragonToothPro>(), damage, 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				Main.projectile[proj].DamageType = DamageClass.Melee;
				thoriumPlayer.dragonToothCharge--;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GreenDragonScale>(), 9);
		obj.AddTile(134);
		obj.Register();
	}
}
