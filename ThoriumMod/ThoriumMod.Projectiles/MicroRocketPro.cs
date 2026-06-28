using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class MicroRocketPro : ThoriumProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__SpreadDry;

		public static TileActionAttempt _003C1_003E__SpreadWater;

		public static TileActionAttempt _003C2_003E__SpreadLava;

		public static TileActionAttempt _003C3_003E__SpreadHoney;
	}

	private const int VisualSpawnThreshold = 297;

	public int ExplosionRadius = -1;

	public int ExplosionHitboxSize = 75;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 24;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		forwardRotation = true;
		fadeInSpeed = 40;
	}

	public override void PostAI()
	{
		if (((ModProjectile)this).Projectile.frame < 2 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f))
		{
			((ModProjectile)this).Projectile.frame = 2 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 2 + 2 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f))
		{
			((ModProjectile)this).Projectile.frame = 2 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		((ModProjectile)this).Projectile.timeLeft = 4;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		((ModProjectile)this).Projectile.timeLeft = 4;
		return false;
	}

	public override void AI()
	{
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			if (((ModProjectile)this).Projectile.ai[0] == 2f)
			{
				ExplosionRadius = 2;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 3f)
			{
				ExplosionHitboxSize = 125;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 4f)
			{
				ExplosionHitboxSize = 125;
				ExplosionRadius = 3;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 5f)
			{
				ExplosionHitboxSize = 100;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 6f)
			{
				ExplosionHitboxSize = 100;
				ExplosionRadius = 2;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 7f)
			{
				ExplosionHitboxSize = 200;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 8f)
			{
				ExplosionHitboxSize = 200;
				ExplosionRadius = 4;
			}
			else if (((ModProjectile)this).Projectile.ai[0] != 9f && ((ModProjectile)this).Projectile.ai[0] != 10f && ((ModProjectile)this).Projectile.ai[0] != 11f)
			{
				_ = ((ModProjectile)this).Projectile.ai[0];
				_ = 12f;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft == 297)
		{
			float num102 = 16f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(1f, 4f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 6, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.5f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && ((ModProjectile)this).Projectile.timeLeft <= 3)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = 255;
			((ModProjectile)this).Projectile.Resize(ExplosionHitboxSize, ExplosionHitboxSize);
		}
		if (((ModProjectile)this).Projectile.timeLeft <= 297)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 10f)
			{
				for (int j = 0; j < 8; j++)
				{
					Vector2 vector71 = Vector2.UnitX * -8f;
					vector71 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * (float)Math.PI / 4f), default(Vector2)) * new Vector2(3f, 8f);
					vector71 = Utils.RotatedBy(vector71, (double)(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f), default(Vector2));
					int num755 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 127, 0f, 0f, 0, default(Color), 1f);
					Main.dust[num755].scale = 1.5f;
					Main.dust[num755].noGravity = true;
					Main.dust[num755].position = ((Entity)((ModProjectile)this).Projectile).Center + vector71;
					Main.dust[num755].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f;
				}
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			for (int k = 0; (float)k < 1f; k++)
			{
				Vector2 value18 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 8f * (float)(k + 1);
				int num765 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 6, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num765].position = ((Entity)((ModProjectile)this).Projectile).Center + value18;
				Main.dust[num765].scale = 1f;
				Main.dust[num765].noGravity = true;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft >= 292)
		{
			return;
		}
		float num766 = ((Entity)((ModProjectile)this).Projectile).Center.X;
		float num767 = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		float num768 = 500f;
		bool flag17 = false;
		for (int l = 0; l < Main.maxNPCs; l++)
		{
			NPC npc = Main.npc[l];
			if (npc.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < num768 * num768 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
			{
				float num769 = ((Entity)npc).position.X + (float)(((Entity)npc).width / 2);
				float num770 = ((Entity)npc).position.Y + (float)(((Entity)npc).height / 2);
				float num771 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num769) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num770);
				if (num771 < num768)
				{
					num768 = num771;
					num766 = num769;
					num767 = num770;
					flag17 = true;
				}
			}
		}
		if (flag17)
		{
			float num772 = 15f;
			Vector2 vector72 = default(Vector2);
			((Vector2)(ref vector72))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num773 = num766 - vector72.X;
			float num774 = num767 - vector72.Y;
			float num775 = (float)Math.Sqrt(num773 * num773 + num774 * num774);
			if (num775 > 0f)
			{
				num775 = num772 / num775;
			}
			num773 *= num775;
			num774 *= num775;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num773) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num774) / 21f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Expected O, but got Unknown
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Expected O, but got Unknown
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Expected O, but got Unknown
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Expected O, but got Unknown
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int i = 0; i < 15; i++)
		{
			int dustIndex = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, 0f, 0f, 100, default(Color), 1f);
			Dust obj = Main.dust[dustIndex];
			obj.velocity *= 1.4f;
		}
		for (int j = 0; j < 20; j++)
		{
			int dustIndex2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 127, 0f, 0f, 100, default(Color), 2f);
			Main.dust[dustIndex2].noGravity = true;
			Dust obj2 = Main.dust[dustIndex2];
			obj2.velocity *= 5f;
			dustIndex2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 127, 0f, 0f, 100, default(Color), 1f);
			Dust obj3 = Main.dust[dustIndex2];
			obj3.velocity *= 3f;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int g = 0; g < 2; g++)
		{
			int goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 1f);
			Main.gore[goreIndex].scale = 0.6f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X + 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y + 0.75f;
			goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 1f);
			Main.gore[goreIndex].scale = 0.8f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X - 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y + 0.75f;
			goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 1f);
			Main.gore[goreIndex].scale = 0.6f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X + 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y - 0.75f;
			goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 1f);
			Main.gore[goreIndex].scale = 0.8f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X - 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y - 0.75f;
		}
		((ModProjectile)this).Projectile.Resize(16, 16);
		if ((((ModProjectile)this).Projectile.ai[0] == 5f || ((ModProjectile)this).Projectile.ai[0] == 6f) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int type = ModContent.ProjectileType<MicroRocketClusterPro>();
			float clusterType = 0f;
			if (((ModProjectile)this).Projectile.ai[0] == 6f)
			{
				clusterType = 1f;
			}
			Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -6f, -3f), type, (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 1f, ((ModProjectile)this).Projectile.owner, clusterType, 0f, 0f);
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 9f && ((ModProjectile)this).Projectile.ai[0] <= 12f)
		{
			int dustType = 31;
			int dustAlpha = 100;
			float dustScale = 1.25f;
			float liquidSize = 2f;
			Point pointCenter = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).Center);
			if (((ModProjectile)this).Projectile.ai[0] == 9f)
			{
				if (Main.netMode != 1)
				{
					Projectile projectile = ((ModProjectile)this).Projectile;
					float num = liquidSize;
					object obj4 = _003C_003EO._003C0_003E__SpreadDry;
					if (obj4 == null)
					{
						TileActionAttempt val = DelegateMethods.SpreadDry;
						_003C_003EO._003C0_003E__SpreadDry = val;
						obj4 = (object)val;
					}
					projectile.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num, (TileActionAttempt)obj4);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 10f)
			{
				dustType = 33;
				dustAlpha = 100;
				liquidSize = 1f;
				if (Main.netMode != 1)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					float num2 = liquidSize;
					object obj5 = _003C_003EO._003C1_003E__SpreadWater;
					if (obj5 == null)
					{
						TileActionAttempt val2 = DelegateMethods.SpreadWater;
						_003C_003EO._003C1_003E__SpreadWater = val2;
						obj5 = (object)val2;
					}
					projectile2.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num2, (TileActionAttempt)obj5);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 11f)
			{
				dustType = 174;
				dustAlpha = 0;
				liquidSize = 1f;
				if (Main.netMode != 1)
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					float num3 = liquidSize;
					object obj6 = _003C_003EO._003C2_003E__SpreadLava;
					if (obj6 == null)
					{
						TileActionAttempt val3 = DelegateMethods.SpreadLava;
						_003C_003EO._003C2_003E__SpreadLava = val3;
						obj6 = (object)val3;
					}
					projectile3.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num3, (TileActionAttempt)obj6);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 12f)
			{
				dustType = 153;
				dustAlpha = 125;
				liquidSize = 1f;
				if (Main.netMode != 1)
				{
					Projectile projectile4 = ((ModProjectile)this).Projectile;
					float num4 = liquidSize;
					object obj7 = _003C_003EO._003C3_003E__SpreadHoney;
					if (obj7 == null)
					{
						TileActionAttempt val4 = DelegateMethods.SpreadHoney;
						_003C_003EO._003C3_003E__SpreadHoney = val4;
						obj7 = (object)val4;
					}
					projectile4.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num4, (TileActionAttempt)obj7);
				}
			}
			for (int k = 0; k < 5; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), dustAlpha, default(Color), dustScale).noGravity = true;
			}
		}
		if (ExplosionRadius > -1 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int explosionRadius = ExplosionRadius;
			Vector2 compareSpot = ((Entity)((ModProjectile)this).Projectile).Center;
			int minTileX = (int)(compareSpot.X / 16f - (float)explosionRadius);
			int maxTileX = (int)(compareSpot.X / 16f + (float)explosionRadius);
			int minTileY = (int)(compareSpot.Y / 16f - (float)explosionRadius);
			int maxTileY = (int)(compareSpot.Y / 16f + (float)explosionRadius);
			Utils.ClampWithinWorld(ref minTileX, ref minTileY, ref maxTileX, ref maxTileY, false, 0, 0);
			bool explodeWalls = ((ModProjectile)this).Projectile.ShouldWallExplode(compareSpot, explosionRadius, minTileX, maxTileX, minTileY, maxTileY);
			((ModProjectile)this).Projectile.ExplodeTiles(compareSpot, explosionRadius, minTileX, maxTileX, minTileY, maxTileY, explodeWalls);
		}
	}
}
