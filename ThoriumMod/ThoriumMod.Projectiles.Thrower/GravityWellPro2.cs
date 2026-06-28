using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Thrower;

public class GravityWellPro2 : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.5f;
	}

	public override void AI()
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (target.CanBeChasedBy((object)null, false) && target.CanBeMoved() && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 22500f)
			{
				float mag = 8f;
				Vector2 vector = ((Entity)target).Center;
				float num4 = ((Entity)((ModProjectile)this).Projectile).Center.X - vector.X;
				float num5 = ((Entity)((ModProjectile)this).Projectile).Center.Y - vector.Y;
				float length = (float)Math.Sqrt(num4 * num4 + num5 * num5);
				if (length > 0f)
				{
					length = mag / length;
				}
				num4 *= length;
				num5 *= length;
				int inert = 5;
				((Entity)target).velocity.X = (((Entity)target).velocity.X * (float)(inert - 1) + num4) / (float)inert;
				((Entity)target).velocity.Y = (((Entity)target).velocity.Y * (float)(inert - 1) + num5) / (float)inert;
			}
		}
		int num6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 272, 0f, 0f, 100, default(Color), 0.75f);
		Dust obj = Main.dust[num6];
		obj.noGravity = true;
		obj.velocity *= 0.75f;
		int num7 = Main.rand.Next(-45, 46);
		int num8 = Main.rand.Next(-50, 51);
		obj.position.X += num7;
		obj.position.Y += num8;
		obj.velocity.X = (0f - (float)num7) * 0.08f;
		obj.velocity.Y = (0f - (float)num8) * 0.08f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item34, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 2; k++)
		{
			float num102 = 20f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(12f, 12f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 173, 0f, 0f, 0, default(Color), 1.25f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
	}
}
