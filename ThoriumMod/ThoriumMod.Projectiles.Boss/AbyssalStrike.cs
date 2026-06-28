using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class AbyssalStrike : ModProjectile
{
	private const float increment = 15f;

	private Vector2 Target => new Vector2(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 20;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AI()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			Vector2 offset = Target - ((Entity)((ModProjectile)this).Projectile).Center;
			float angle = (float)Math.Atan2(offset.Y, offset.X);
			angle = ((!(offset.X <= 0f)) ? (angle - (float)Math.PI * 7f / 8f) : (angle + (float)Math.PI * 7f / 8f));
			Vector2 targetOffset = 15f * new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
			Add(((Entity)((ModProjectile)this).Projectile).position + targetOffset);
			((ModProjectile)this).Projectile.localAI[1] = 1f;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(Target) <= 225f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
		if (((ModProjectile)this).Projectile.localAI[0] > 0f)
		{
			if (((ModProjectile)this).Projectile.localAI[0] < 25f)
			{
				Vector2 offset2 = ((Entity)((ModProjectile)this).Projectile).position - ((ModProjectile)this).Projectile.oldPos[0];
				Add(((Entity)((ModProjectile)this).Projectile).position + offset2);
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
			else
			{
				Remove();
			}
			return;
		}
		Vector2 offset3 = ((Entity)((ModProjectile)this).Projectile).position - ((ModProjectile)this).Projectile.oldPos[0];
		Vector2 goal = Target - ((Entity)((ModProjectile)this).Projectile).Center;
		int triesLeft = (int)(((Vector2)(ref goal)).Length() / 15f);
		double offsetAngle = Math.Atan2(offset3.Y, offset3.X);
		double goalAngle = Math.Atan2(goal.Y, goal.X);
		double num = Math.PI - Math.Abs(Math.PI - Math.Abs(offsetAngle - goalAngle));
		double angleIncrement = num / (double)triesLeft;
		if (num >= Math.PI / 8.0 && angleIncrement < Math.PI / 16.0)
		{
			angleIncrement = Math.PI / 16.0;
		}
		double targetAngle1 = offsetAngle + angleIncrement;
		double targetAngle2 = offsetAngle - angleIncrement;
		double num2 = Math.PI - Math.Abs(Math.PI - Math.Abs(targetAngle1 - goalAngle));
		double error2 = Math.PI - Math.Abs(Math.PI - Math.Abs(targetAngle2 - goalAngle));
		Vector2 targetOffset2 = Vector2.Zero;
		targetOffset2 = ((!(num2 < error2)) ? (15f * new Vector2((float)Math.Cos(targetAngle2), (float)Math.Sin(targetAngle2))) : (15f * new Vector2((float)Math.Cos(targetAngle1), (float)Math.Sin(targetAngle1))));
		Add(((Entity)((ModProjectile)this).Projectile).position + targetOffset2);
	}

	public void Add(Vector2 position)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			((ModProjectile)this).Projectile.oldPos[k] = ((ModProjectile)this).Projectile.oldPos[k - 1];
		}
		((ModProjectile)this).Projectile.oldPos[0] = ((Entity)((ModProjectile)this).Projectile).position;
		((Entity)((ModProjectile)this).Projectile).position = position;
	}

	public void Remove()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		int k;
		for (k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero)
			{
				if (k == 0)
				{
					((Entity)((ModProjectile)this).Projectile).active = false;
				}
				else
				{
					((ModProjectile)this).Projectile.oldPos[k - 1] = Vector2.Zero;
				}
				return;
			}
		}
		((ModProjectile)this).Projectile.oldPos[k - 1] = Vector2.Zero;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero)
			{
				return null;
			}
			projHitbox.X = (int)((ModProjectile)this).Projectile.oldPos[k].X;
			projHitbox.Y = (int)((ModProjectile)this).Projectile.oldPos[k].Y;
			if (((Rectangle)(ref projHitbox)).Intersects(targetHitbox))
			{
				return true;
			}
		}
		return null;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor * 0.5f) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color * 0.35f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		float num102 = 25f;
		for (int i = 0; (float)i < num102; i++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(10f, 10f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
			int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 67, 0f, 0f, 0, default(Color), 1.5f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
			Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 2f;
		}
	}
}
