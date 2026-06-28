using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Projectiles;

public class OneirophobiaMinion : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<TrueDamage>.Instance;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.minion = true;
	}

	public override void AI()
	{
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!player.GetModPlayer<ThoriumPlayer>().oneirophobic)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		NPC target = null;
		float maxRange = 2400f;
		if (player.HasMinionAttackTargetNPC)
		{
			target = Main.npc[player.MinionAttackTargetNPC];
		}
		else
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)Main.npc[i]).Distance(((Entity)player).Center) < maxRange)
				{
					maxRange = ((Entity)Main.npc[i]).Distance(((Entity)player).Center);
					target = Main.npc[i];
				}
			}
		}
		if (target == null)
		{
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, player.MountedCenter - new Vector2((float)(((Entity)player).width + 24), 16f) * player.Directions, 0.4f);
			((ModProjectile)this).Projectile.rotation = MathHelper.Lerp(((ModProjectile)this).Projectile.rotation, MathHelper.ToRadians((((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X) ? 75f : 115f), 0.2f);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.ai[0] = 0f;
			return;
		}
		Vector2 shootDir = Vector2.Normalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center);
		Vector2 shootDist = ((Entity)target).Size;
		shootDist.X += 160f;
		shootDist.Y += 160f;
		if ((((ModProjectile)this).Projectile.ai[0] >= 30f && ((ModProjectile)this).Projectile.ai[0] <= 40f) || (((ModProjectile)this).Projectile.ai[0] >= 60f && ((ModProjectile)this).Projectile.ai[0] <= 70f) || (((ModProjectile)this).Projectile.ai[0] >= 90f && ((ModProjectile)this).Projectile.ai[0] <= 100f))
		{
			if (((ModProjectile)this).Projectile.ai[0] % 30f == 0f)
			{
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)target).Center + ((Entity)target).velocity - ((Entity)((ModProjectile)this).Projectile).Center) * 32f;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				SoundEngine.PlaySound(ref SoundID.Item60, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).position = ((Entity)projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity;
			((ModProjectile)this).Projectile.Damage();
		}
		else
		{
			if (((ModProjectile)this).Projectile.ai[0] > 120f && ((ModProjectile)this).Projectile.ai[0] % 15f == 0f)
			{
				Vector2 shootPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(70f, (float)((Math.Abs(((ModProjectile)this).Projectile.rotation) < (float)Math.PI / 2f) ? 6 : (-6))), (double)Utils.ToRotation(shootDir), default(Vector2)) * ((ModProjectile)this).Projectile.scale;
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					if (((ModProjectile)this).Projectile.ai[0] == 180f)
					{
						int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), shootPos, shootDir * 16f, ModContent.ProjectileType<OneirophobiaLaser>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
					}
					else
					{
						for (int j = -1; j <= 1; j++)
						{
							if ((((ModProjectile)this).Projectile.ai[0] == 135f) ? (j == 0) : ((((ModProjectile)this).Projectile.ai[0] == 150f) ? ((byte)j != 0) : (((ModProjectile)this).Projectile.ai[0] > 150f)))
							{
								int z2 = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), shootPos, Utils.RotatedBy(shootDir, (double)((float)Math.PI / 4f * (float)j * 0.5f), default(Vector2)) * 12f, ModContent.ProjectileType<OneirophobiaBolt>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, ((ModProjectile)this).Projectile.scale, (float)(((Entity)target).whoAmI + 1), 0f);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
							}
						}
					}
				}
				SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)shootPos, (SoundUpdateCallback)null);
				shootDist.X += 80f;
				shootDist.Y += 80f;
			}
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)target).Center - shootDir * shootDist, 0.4f);
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(shootDir);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		}
		if ((((ModProjectile)this).Projectile.ai[0] += 1f) > 180f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int k = 1; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(224, 166, 234, 0), new Color(188, 109, 219, 0), (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.5f, ((ModProjectile)this).Projectile.oldRot[k], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((!(Math.Abs(((ModProjectile)this).Projectile.oldRot[k]) < (float)Math.PI / 2f)) ? 2 : 0), 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((!(Math.Abs(((ModProjectile)this).Projectile.rotation) < (float)Math.PI / 2f)) ? 2 : 0), 0f);
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center - Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 16f * ((ModProjectile)this).Projectile.scale, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 78f * ((ModProjectile)this).Projectile.scale, 24f * ((ModProjectile)this).Projectile.scale, ref point);
	}
}
