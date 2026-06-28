using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Transform;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.TransformItems;

public class SoulLink : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		isTransformation = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DummyDamage>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool CanUseItem(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			if (thoriumPlayer.transformSinisterAcorn)
			{
				return true;
			}
			if (thoriumPlayer.transformCyberneticSphere)
			{
				return true;
			}
			if (thoriumPlayer.transformAmphibianEgg)
			{
				return true;
			}
			if (thoriumPlayer.transformMagmaCharm)
			{
				return true;
			}
			if (thoriumPlayer.transformGoldenScale)
			{
				return true;
			}
			if (thoriumPlayer.transformVampireCatalyst)
			{
				return player.statLife > 4;
			}
			if (thoriumPlayer.transformFakeCoin)
			{
				return true;
			}
			if (thoriumPlayer.transformColeopteraKeepsake)
			{
				return true;
			}
		}
		else
		{
			if (thoriumPlayer.transformSinisterAcorn)
			{
				return true;
			}
			if (thoriumPlayer.transformCyberneticSphere)
			{
				return true;
			}
			if (thoriumPlayer.transformAmphibianEgg)
			{
				return true;
			}
			if (thoriumPlayer.transformMagmaCharm)
			{
				return true;
			}
			if (thoriumPlayer.transformGoldenScale)
			{
				return true;
			}
			if (thoriumPlayer.transformVampireCatalyst)
			{
				return true;
			}
			if (thoriumPlayer.transformFakeCoin)
			{
				return true;
			}
			if (thoriumPlayer.transformColeopteraKeepsake)
			{
				return true;
			}
		}
		return false;
	}

	public override void UseAnimation(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			if (thoriumPlayer.transformSinisterAcorn)
			{
				((ModItem)this).Item.useTime = 38;
				((ModItem)this).Item.useAnimation = 38;
				((ModItem)this).Item.shootSpeed = 5f;
			}
			else if (thoriumPlayer.transformCyberneticSphere)
			{
				((ModItem)this).Item.useTime = 20;
				((ModItem)this).Item.useAnimation = 20;
				((ModItem)this).Item.shootSpeed = 0f;
			}
			else if (thoriumPlayer.transformAmphibianEgg)
			{
				((ModItem)this).Item.useTime = 34;
				((ModItem)this).Item.useAnimation = 34;
				((ModItem)this).Item.shootSpeed = 0f;
			}
			else if (thoriumPlayer.transformMagmaCharm)
			{
				((ModItem)this).Item.useTime = 2;
				((ModItem)this).Item.useAnimation = 2;
				((ModItem)this).Item.shootSpeed = 0f;
			}
			else if (thoriumPlayer.transformGoldenScale)
			{
				((ModItem)this).Item.useTime = 28;
				((ModItem)this).Item.useAnimation = 28;
				((ModItem)this).Item.shootSpeed = 4f;
			}
			else if (thoriumPlayer.transformVampireCatalyst)
			{
				((ModItem)this).Item.useTime = 26;
				((ModItem)this).Item.useAnimation = 26;
				((ModItem)this).Item.shootSpeed = 4f;
			}
			else if (thoriumPlayer.transformFakeCoin)
			{
				((ModItem)this).Item.useTime = 38;
				((ModItem)this).Item.useAnimation = 38;
				((ModItem)this).Item.shootSpeed = 5f;
			}
			else if (thoriumPlayer.transformColeopteraKeepsake)
			{
				((ModItem)this).Item.useTime = 20;
				((ModItem)this).Item.useAnimation = 20;
				((ModItem)this).Item.shootSpeed = 0f;
			}
		}
		else if (thoriumPlayer.transformSinisterAcorn)
		{
			((ModItem)this).Item.useTime = 30;
			((ModItem)this).Item.useAnimation = 30;
			((ModItem)this).Item.shootSpeed = 0f;
		}
		else if (thoriumPlayer.transformCyberneticSphere)
		{
			((ModItem)this).Item.useTime = 20;
			((ModItem)this).Item.useAnimation = 20;
			((ModItem)this).Item.shootSpeed = 0f;
		}
		else if (thoriumPlayer.transformAmphibianEgg)
		{
			((ModItem)this).Item.useTime = 20;
			((ModItem)this).Item.useAnimation = 20;
			((ModItem)this).Item.shootSpeed = 4f;
		}
		else if (thoriumPlayer.transformMagmaCharm)
		{
			((ModItem)this).Item.useTime = 20;
			((ModItem)this).Item.useAnimation = 20;
			((ModItem)this).Item.shootSpeed = 5f;
		}
		else if (thoriumPlayer.transformGoldenScale)
		{
			((ModItem)this).Item.useTime = 6;
			((ModItem)this).Item.useAnimation = 6;
			((ModItem)this).Item.shootSpeed = 5f;
		}
		else if (thoriumPlayer.transformVampireCatalyst)
		{
			((ModItem)this).Item.useTime = 32;
			((ModItem)this).Item.useAnimation = 32;
			((ModItem)this).Item.shootSpeed = 15f;
		}
		else if (thoriumPlayer.transformFakeCoin)
		{
			((ModItem)this).Item.useTime = 36;
			((ModItem)this).Item.useAnimation = 36;
			((ModItem)this).Item.shootSpeed = 0f;
		}
		else if (thoriumPlayer.transformColeopteraKeepsake)
		{
			((ModItem)this).Item.useTime = 10;
			((ModItem)this).Item.useAnimation = 10;
			((ModItem)this).Item.shootSpeed = 8f;
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			if (thoriumPlayer.transformSinisterAcorn)
			{
				SoundEngine.PlaySound(ref SoundID.Item19, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				int numberProjectiles = 3 + Main.rand.Next(2);
				for (int i = 0; i < numberProjectiles; i++)
				{
					Vector2 perturbedSpeed = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(15f));
					float scale = 1f - Utils.NextFloat(Main.rand) * 0.3f;
					perturbedSpeed *= scale;
					Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 16f, perturbedSpeed.X, perturbedSpeed.Y, ModContent.ProjectileType<SquirrelNut>(), 6, 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			if (thoriumPlayer.transformCyberneticSphere)
			{
				int bomb = ModContent.ProjectileType<LargeCyberSphereBomb>();
				if (player.ownedProjectileCounts[bomb] < 1)
				{
					Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 6f, 0f, 0f, bomb, 125, 6f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			if (thoriumPlayer.transformAmphibianEgg)
			{
				SoundEngine.PlaySound(ref SoundID.Item111, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 14f, 6f, 0f, ModContent.ProjectileType<FrogCloud>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 14f, -6f, 0f, ModContent.ProjectileType<FrogCloud>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformMagmaCharm)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position.X - (float)(((Entity)player).direction * 18), position.Y + 8f, (0f - ((Entity)player).velocity.X) * 0.25f, 0f, ModContent.ProjectileType<MagmaCharmPro2>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformGoldenScale)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)(((Entity)player).direction * 8), position.Y - 22f, velocity.X * 1.15f, velocity.Y, ModContent.ProjectileType<FishBubble2>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformVampireCatalyst)
			{
				CombatText.NewText(player.getRect(), CombatTextHelper.DamagedFriendlyReduced, 4, false, false);
				player.statLife -= 4;
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 10f, velocity.X, velocity.Y, ModContent.ProjectileType<CatalystBlood>(), 30, 3.5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformFakeCoin)
			{
				SoundEngine.PlaySound(ref SoundID.Item50, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				int numberProjectiles2 = 3 + Main.rand.Next(3);
				for (int j = 0; j < numberProjectiles2; j++)
				{
					Vector2 perturbedSpeed2 = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(15f));
					float scale2 = 1f - Utils.NextFloat(Main.rand) * 0.3f;
					perturbedSpeed2 *= scale2;
					Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 16f, perturbedSpeed2.X, perturbedSpeed2.Y, ModContent.ProjectileType<CoinPro>(), 20, 3f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			if (thoriumPlayer.transformColeopteraKeepsake)
			{
				SoundEngine.PlaySound(ref SoundID.Zombie44, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				player.AddBuff(ModContent.BuffType<BeetleCarapace>(), 180, false, false);
				for (int k = 0; k < 12; k++)
				{
					int dust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 98, (float)Main.rand.Next(-7, 7), (float)Main.rand.Next(-7, 7), 100, default(Color), 1.25f);
					Main.dust[dust].noGravity = true;
				}
			}
		}
		else
		{
			if (thoriumPlayer.transformSinisterAcorn)
			{
				((Entity)player).velocity.X = 10f * (float)((Entity)player).direction;
				thoriumPlayer.transformDashTimer = 15;
			}
			if (thoriumPlayer.transformCyberneticSphere)
			{
				int bomb2 = ModContent.ProjectileType<CyberSphereBomb>();
				for (int l = 0; l < Main.maxProjectiles; l++)
				{
					Projectile projectile = Main.projectile[l];
					if (((Entity)projectile).active && projectile.type == bomb2)
					{
						projectile.ai[0] += 1f;
					}
				}
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 10f, 0f, 0f, bomb2, 65, 3f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformAmphibianEgg)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 16f, velocity.X, velocity.Y, ModContent.ProjectileType<FrogBubble>(), 12, 3.5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformMagmaCharm)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)(((Entity)player).direction * 14), position.Y + 4f, velocity.X * 1.15f, velocity.Y, ModContent.ProjectileType<MagmaCharmPro>(), 12, 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformGoldenScale)
			{
				SoundEngine.PlaySound(ref SoundID.Item85, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				velocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(10f));
				Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)(((Entity)player).direction * 8), position.Y - 20f, velocity.X * 1.15f, velocity.Y, ModContent.ProjectileType<FishBubble>(), 10, 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.transformVampireCatalyst)
			{
				SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				float numberProjectiles3 = 2f;
				float rotation = MathHelper.ToRadians(5f);
				position += Vector2.Normalize(velocity) * 45f;
				for (int m = 0; (float)m < numberProjectiles3; m++)
				{
					Vector2 perturbedSpeed3 = Utils.RotatedBy(velocity, (double)MathHelper.Lerp(0f - rotation, rotation, (float)m / (numberProjectiles3 - 1f)), default(Vector2)) * 0.2f;
					Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 10f, perturbedSpeed3.X * 1.25f, perturbedSpeed3.Y * 1.25f, ModContent.ProjectileType<CatalystTooth>(), 15, 3f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			if (thoriumPlayer.transformFakeCoin)
			{
				((Entity)player).velocity.X = 12f * (float)((Entity)player).direction;
				((Entity)player).velocity.Y -= 3f;
				thoriumPlayer.transformDashTimer = 15;
			}
			if (thoriumPlayer.transformColeopteraKeepsake)
			{
				velocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(15f));
				Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)(((Entity)player).direction * 8), position.Y - 10f, velocity.X, velocity.Y, ModContent.ProjectileType<BeetleThorn>(), 38, 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
		return false;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected O, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected O, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected O, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected O, but got Unknown
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Expected O, but got Unknown
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Expected O, but got Unknown
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Expected O, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Expected O, but got Unknown
		Player player = Main.LocalPlayer;
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		int index8 = -1;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Name.Equals("ItemName"))
			{
				index8 = i;
				break;
			}
		}
		list.Insert(index8 + 1, new TooltipLine(((ModType)this).Mod, "TransformationTag2", "-Early Testing-"));
		foreach (TooltipLine line2 in list)
		{
			if (line2.Mod == "ThoriumMod" && line2.Name == "TransformationTag2")
			{
				line2.OverrideColor = new Color(255, 51, 51);
			}
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.transformSinisterAcorn)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to throw a volley of acorns"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to dash forward, damaging an enemy in the process"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "15 symbiotic damage"));
		}
		else if (thoriumPlayer.transformAmphibianEgg)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to release a toxic haze on either side of you"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to spit a heavy bubble that deals increased damage to poisoned enemies"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "12 symbiotic damage"));
		}
		else if (thoriumPlayer.transformMagmaCharm)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to leave a trail of burning napalm"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to spit a stream of burning lava"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "12 symbiotic damage"));
		}
		else if (thoriumPlayer.transformGoldenScale)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to blow a larger bubble that stuns enemies or replenishes ally breath"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to release a water-bound bubble stream"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "10 symbiotic damage"));
		}
		else if (thoriumPlayer.transformVampireCatalyst)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to spit a bouncing globule of blood at the cost of 4 life"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to fire pair of life stealing teeth"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "15 symbiotic damage"));
		}
		else if (thoriumPlayer.transformFakeCoin)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to belch a volley of coins"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to leap forward, damaging an enemy in the process"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "50 symbiotic damage"));
		}
		else if (thoriumPlayer.transformColeopteraKeepsake)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to harden your carapace, giving you damage reduction and a thorns effect briefly"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to release a storm of venomous beetle needles"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "38 symbiotic damage"));
		}
		else if (thoriumPlayer.transformCyberneticSphere)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Right click to drop a large scale timed explosive"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText2", "Left click to place a timed explosive that boosts you upwards"));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText3", "65 symbiotic damage"));
		}
		else
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Allows you to use unique abilities while transformed"));
		}
		base.ModifyTooltips(list);
	}
}
