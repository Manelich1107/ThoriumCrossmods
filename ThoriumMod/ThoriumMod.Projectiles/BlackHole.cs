using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class BlackHole : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		int time = 300 - ((ModProjectile)this).Projectile.timeLeft;
		float pulse = 0.1f * ((float)Math.Sin((float)Math.PI / 30f * (float)time) + (float)(time / 500)) + 1f;
		((ModProjectile)this).Projectile.scale = pulse;
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (target.CanBeChasedBy((object)null, false) && target.CanBeMoved() && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 22500f)
			{
				float num3 = 8f;
				Vector2 vector = ((Entity)target).Center;
				float num4 = ((Entity)((ModProjectile)this).Projectile).Center.X - vector.X;
				float num5 = ((Entity)((ModProjectile)this).Projectile).Center.Y - vector.Y;
				float num6 = (float)Math.Sqrt(num4 * num4 + num5 * num5);
				if (num6 > 0f)
				{
					num6 = num3 / num6;
				}
				num4 *= num6;
				num5 *= num6;
				int num7 = 5;
				((Entity)target).velocity.X = (((Entity)target).velocity.X * (float)(num7 - 1) + num4) / (float)num7;
				((Entity)target).velocity.Y = (((Entity)target).velocity.Y * (float)(num7 - 1) + num5) / (float)num7;
			}
		}
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] >= 0f)
		{
			float num102 = 65f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(150f, 150f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 173, 0f, 0f, 27, new Color(190, 0, 165), 1f);
				Main.dust[num104].scale = 1.5f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = -1f * (((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 0f);
			}
			((ModProjectile)this).Projectile.ai[0] = -8f;
		}
		float test = 0.2f + (float)(300 - ((ModProjectile)this).Projectile.timeLeft) / 300f;
		if (!(Utils.NextFloat(Main.rand) < test))
		{
			return;
		}
		for (int k = 0; k < ((((ModProjectile)this).Projectile.timeLeft >= 100) ? 1 : 2); k++)
		{
			float num105 = 50f;
			float rot = (float)Main.rand.Next() * 50f;
			Vector2 vector13 = Vector2.UnitX * 0f;
			vector13 += -Utils.RotatedBy(Vector2.UnitY, (double)(rot * ((float)Math.PI * 2f / num105)), default(Vector2)) * new Vector2(160f, 160f);
			vector13 = Utils.RotatedBy(vector13, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
			if (Utils.NextBool(Main.rand, 3))
			{
				int num106 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ModContent.DustType<VoidHeartDust>(), 0f, 0f, 0, default(Color), 1f);
				Main.dust[num106].scale = 1.25f;
				Main.dust[num106].position = ((Entity)((ModProjectile)this).Projectile).Center + vector13;
				Main.dust[num106].velocity = -1f * (((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * 16.5f);
				Main.dust[num106].fadeIn = 1f;
			}
			else
			{
				int num107 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 27, 0f, 0f, 255, new Color(255, 98, 236), 1f);
				Main.dust[num107].scale = 1.75f;
				Main.dust[num107].noGravity = true;
				Main.dust[num107].position = ((Entity)((ModProjectile)this).Projectile).Center + vector13;
				Main.dust[num107].velocity = -1f * (((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * 20.5f);
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item34, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 16; k++)
		{
			int blackHoleKillDust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ModContent.DustType<VoidHeartDust>(), 0f, 0f, 0, default(Color), 1f);
			Dust obj = Main.dust[blackHoleKillDust];
			obj.velocity *= Utils.NextFloat(Main.rand) * 2f + 1f;
			Main.dust[blackHoleKillDust].scale = 1.6f + (float)Main.rand.Next(10) * 0.2f;
			Main.dust[blackHoleKillDust].fadeIn = 1f;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
