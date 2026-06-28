using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class SpinPro1 : ModProjectile
{
	public bool bitherial = true;

	public int delay;

	public float theta;

	public float vel;

	public float tVel;

	public float distance;

	public Vector2 origin;

	public Vector2 originV;

	public double mag = 50.0;

	public override void SetDefaults()
	{
		mag = 50.0;
		theta = 0f;
		vel = 0f;
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 320;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AI()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (origin.X == 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.spriteDirection += ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
			origin.X = ((Entity)((ModProjectile)this).Projectile).position.X;
			origin.Y = ((Entity)((ModProjectile)this).Projectile).position.Y;
			originV.X = ((Entity)((ModProjectile)this).Projectile).velocity.X;
			originV.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y;
		}
		bitherial = true;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += ((((ModProjectile)this).Projectile.spriteDirection > 0) ? 0.15f : (-0.15f));
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			theta -= 0.10466667f;
		}
		else
		{
			theta += 0.10466667f;
		}
		origin += originV / 5f;
		double targetX = (double)origin.X + mag * Math.Cos((double)theta + 3.14) - (double)(((Entity)((ModProjectile)this).Projectile).width / 2);
		double targetY = (double)origin.Y + mag * Math.Sin((double)theta + 3.14);
		distance = (float)Math.Sqrt((targetX - (double)((Entity)((ModProjectile)this).Projectile).position.X) * (targetX - (double)((Entity)((ModProjectile)this).Projectile).position.X) + (targetY - (double)((Entity)((ModProjectile)this).Projectile).position.Y) * (targetY - (double)((Entity)((ModProjectile)this).Projectile).position.Y));
		tVel = distance / 6f;
		if (vel < tVel)
		{
			vel += 0.2f;
			vel *= 1.1f;
		}
		if (vel > tVel)
		{
			vel -= 0.1f;
			vel *= 0.95f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X = (float)Math.Abs(((double)((Entity)((ModProjectile)this).Projectile).position.X - targetX) / (double)distance * (double)vel);
		if (targetX < (double)((Entity)((ModProjectile)this).Projectile).position.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X *= -1f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y = (float)Math.Abs(((double)((Entity)((ModProjectile)this).Projectile).position.Y - targetY) / (double)distance * (double)vel);
		if (targetY < (double)((Entity)((ModProjectile)this).Projectile).position.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y *= -1f;
		}
	}
}
