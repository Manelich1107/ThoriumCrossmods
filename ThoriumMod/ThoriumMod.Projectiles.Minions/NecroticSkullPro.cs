using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class NecroticSkullPro : WhipFlyBase
{
	private int numTicksForTravel = 5;

	private int flyMax;

	public Vector2 TargetPosition => new Vector2(((ModProjectile)this).Projectile.ai[1], ((ModProjectile)this).Projectile.ai[2]);

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 3600;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * (0.75f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			float scaleDown = 1f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			float alphaDown = 0.5f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, lightColor * alphaDown * ((ModProjectile)this).Projectile.Opacity * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, scaleDown, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!player.GetThoriumPlayer().accNecroticSkull || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.FixProjectileOverlap(1f, 0.05f);
			ProjectileExtras.TeleportIfTooFar(((ModProjectile)this).Projectile, ((Entity)player).Center);
			Vector2 dir = ((Entity)player).Center + new Vector2(0f, -60f) - ((Entity)((ModProjectile)this).Projectile).Center;
			float len = ((Vector2)(ref dir)).Length();
			if (len > 70f)
			{
				dir = Utils.SafeNormalize(dir, Vector2.Zero);
				dir *= 12f;
				if (len > 500f)
				{
					dir *= 15f;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * 20f + dir) / 21f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Vector2 vec = TargetPosition;
			if (flyMax == 0)
			{
				flyMax = player.ownedProjectileCounts[((ModProjectile)this).Projectile.type];
				float playerToTargetLength = ((Entity)player).Distance(vec);
				numTicksForTravel += (int)(playerToTargetLength / 160f);
				((Entity)((ModProjectile)this).Projectile).velocity = (vec - ((Entity)((ModProjectile)this).Projectile).Center) / (float)numTicksForTravel;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(vec) <= 100f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
				((ModProjectile)this).Projectile.ai[0] = 2f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			float totalDamage = base.StoredDamage + 0.0001f;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile otherFly = Main.projectile[i];
				if (((Entity)otherFly).active && otherFly.owner == ((ModProjectile)this).Projectile.owner && ((Entity)otherFly).whoAmI != ((Entity)((ModProjectile)this).Projectile).whoAmI && otherFly.type == ((ModProjectile)this).Projectile.type && otherFly.ai[0] >= 1f && otherFly.ModProjectile is WhipFlyBase fly)
				{
					totalDamage += fly.StoredDamage;
					otherFly.Kill();
				}
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				int flyProjectile = ModContent.ProjectileType<NecroticSkullPro2>();
				float initialAngle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
				float angleStep = (float)Math.PI * 2f / (float)flyMax;
				float angleVariance = angleStep / 2f;
				float speed = 3f;
				float speedVariance = 0.8f;
				for (int k = 0; k < flyMax; k++)
				{
					Vector2 velocity = Utils.RotatedBy(Vector2.UnitY, (double)(initialAngle + (float)k * angleStep + Utils.NextFloat(Main.rand, angleVariance)), default(Vector2)) * (speed + Utils.NextFloat(Main.rand, speedVariance));
					Projectile.NewProjectile(source, TargetPosition, velocity, flyProjectile, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
				int damage = (int)totalDamage;
				Projectile.NewProjectile(source, TargetPosition, Vector2.Zero, ModContent.ProjectileType<WhipExplosionPro>(), damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)flyMax, 0f, 0f);
			}
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 5)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 4)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
