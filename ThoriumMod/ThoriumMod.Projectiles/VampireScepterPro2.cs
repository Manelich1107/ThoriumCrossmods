using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class VampireScepterPro2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		int num376 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 150, default(Color), 0.75f);
		Main.dust[num376].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X;
		Main.dust[num376].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		Dust obj = Main.dust[num376];
		obj.velocity *= 0f;
		Main.dust[num376].noGravity = true;
		for (int i = 0; i < 3; i++)
		{
			float num377 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
			float num378 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
			int num379 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 175, default(Color), 1.25f);
			Main.dust[num379].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num377;
			Main.dust[num379].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num378;
			Dust obj2 = Main.dust[num379];
			obj2.velocity *= 0f;
			Main.dust[num379].noGravity = true;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float num479 = 2000f;
		if (!((Entity)player).active)
		{
			return;
		}
		float num481 = ((Entity)player).Center.X;
		float num482 = ((Entity)player).Center.Y;
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - num482) < num479)
		{
			float num488 = 12f;
			Vector2 vector38 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num489 = num481 - vector38.X;
			float num490 = num482 - vector38.Y;
			float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
			if (num491 > 0f)
			{
				num491 = num488 / num491;
			}
			num489 *= num491;
			num490 *= num491;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num489) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num490) / 21f;
		}
		if (((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 1600f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 150, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
