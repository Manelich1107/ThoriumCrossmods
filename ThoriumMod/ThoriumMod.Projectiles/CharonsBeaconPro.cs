using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace ThoriumMod.Projectiles;

public class CharonsBeaconPro : ThoriumProjectile
{
	private UnifiedRandom rng;

	public override string Texture => "ThoriumMod/Empty";

	public UnifiedRandom Rng
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (rng == null)
			{
				rng = new UnifiedRandom(RandomSeed / (1 + ((ModProjectile)this).Projectile.identity));
			}
			return rng;
		}
	}

	public int RandomSeed
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public int WobbleTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public int VisualTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(323, 180, false);
	}

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override void AI()
	{
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.timeLeft == 150)
		{
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 125, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Size / 2f - ((Entity)player).Center;
				float speed = 8f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = vector;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 150)
		{
			((ModProjectile)this).Projectile.friendly = true;
			for (int num363 = 0; num363 < 2; num363++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, 0f, 0f, 100, default(Color), 1.35f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Dust obj = Main.dust[num366];
				obj.velocity *= 0f;
				Main.dust[num366].noGravity = true;
			}
			VisualTimer++;
			if (VisualTimer > 10)
			{
				VisualTimer = 0;
				float num367 = 15f;
				for (int i = 0; (float)i < num367; i++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num367)), default(Vector2)) * new Vector2(2f, 6f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
					int num368 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 127, 0f, 0f, 0, default(Color), 1.25f);
					Main.dust[num368].noGravity = true;
					Main.dust[num368].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
					Main.dust[num368].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
				}
			}
			float num477 = ((Entity)((ModProjectile)this).Projectile).Center.X;
			float num478 = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			float num479 = 500f;
			bool flag17 = false;
			for (int j = 0; j < Main.maxNPCs; j++)
			{
				NPC npc = Main.npc[j];
				if (npc.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < num479 * num479 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
				{
					float num481 = ((Entity)npc).Center.X;
					float num482 = ((Entity)npc).Center.Y;
					float num483 = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - num482);
					if (num483 < num479)
					{
						num479 = num483;
						num477 = num481;
						num478 = num482;
						flag17 = true;
					}
				}
			}
			if (flag17)
			{
				float num488 = 12f;
				Vector2 vector38 = ((Entity)((ModProjectile)this).Projectile).Center;
				float num489 = num477 - vector38.X;
				float num490 = num478 - vector38.Y;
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
		}
		else
		{
			WobbleTimer++;
			if (WobbleTimer > 2)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -0.25f, 0.25f);
				((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -0.25f, 0.25f);
				WobbleTimer = 0;
			}
			int num492 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, 0f, 0f, 100, default(Color), 1f);
			Main.dust[num492].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X;
			Main.dust[num492].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			Dust obj2 = Main.dust[num492];
			obj2.velocity *= 0f;
			Main.dust[num492].noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 100, default(Color), 1.15f);
			Main.dust[dust].noGravity = true;
		}
	}
}
