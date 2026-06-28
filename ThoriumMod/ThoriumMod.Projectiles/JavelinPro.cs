using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class JavelinPro : ThoriumProjectile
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

	public int ExplosionHitboxSize = 700;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 36;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		forwardRotation = true;
	}

	public override void PostAI()
	{
		if (((ModProjectile)this).Projectile.frame < 3 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f))
		{
			((ModProjectile)this).Projectile.frame = 3 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 3 + 3 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f))
		{
			((ModProjectile)this).Projectile.frame = 3 * (int)(((ModProjectile)this).Projectile.ai[0] - 1f);
		}
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>("ThoriumMod/Projectiles/JavelinPro_Glowmask", (AssetRequestMode)2).Value);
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
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			if (((ModProjectile)this).Projectile.ai[0] == 2f)
			{
				ExplosionRadius = 4;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 3f)
			{
				ExplosionHitboxSize = 800;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 4f)
			{
				ExplosionHitboxSize = 800;
				ExplosionRadius = 5;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 5f)
			{
				ExplosionHitboxSize = 800;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 6f)
			{
				ExplosionHitboxSize = 800;
				ExplosionRadius = 5;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 7f)
			{
				ExplosionHitboxSize = 1000;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 8f)
			{
				ExplosionHitboxSize = 1000;
				ExplosionRadius = 6;
			}
			else if (((ModProjectile)this).Projectile.ai[0] != 9f && ((ModProjectile)this).Projectile.ai[0] != 10f && ((ModProjectile)this).Projectile.ai[0] != 11f)
			{
				_ = ((ModProjectile)this).Projectile.ai[0];
				_ = 12f;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft == 297)
		{
			float num102 = 20f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(2f, 6f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 75, 0f, 0f, 0, default(Color), 1f);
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
		else
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.25f, 0.45f, 0.2f);
		}
		if (((ModProjectile)this).Projectile.timeLeft <= 297)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 10f)
			{
				for (int j = 0; j < 8; j++)
				{
					Vector2 vector71 = Vector2.UnitX * -8f;
					vector71 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * (float)Math.PI / 4f), default(Vector2)) * new Vector2(4f, 8f);
					vector71 = Utils.RotatedBy(vector71, (double)(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f), default(Vector2));
					int num755 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 75, 0f, 0f, 0, default(Color), 1f);
					Main.dust[num755].scale = 1.5f;
					Main.dust[num755].noGravity = true;
					Main.dust[num755].position = ((Entity)((ModProjectile)this).Projectile).Center + vector71;
					Main.dust[num755].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f;
				}
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			Vector2 value18 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 8f;
			int num765 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 75, 0f, 0f, 0, default(Color), 2f);
			Main.dust[num765].position = ((Entity)((ModProjectile)this).Projectile).Center + value18;
			Main.dust[num765].noGravity = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft >= 292)
		{
			return;
		}
		float num766 = ((Entity)((ModProjectile)this).Projectile).Center.X;
		float num767 = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		float num768 = 500f;
		bool flag17 = false;
		for (int k = 0; k < Main.maxNPCs; k++)
		{
			NPC npc = Main.npc[k];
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
			float num772 = 8f;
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
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Expected O, but got Unknown
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Expected O, but got Unknown
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Expected O, but got Unknown
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Expected O, but got Unknown
		SoundEngine.PlaySound(ref SoundID.Item92, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		SoundEngine.PlaySound(ref SoundID.Item165, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 25; k++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 22, 22, 55, Utils.NextFloat(Main.rand, -25f, 25f), Utils.NextFloat(Main.rand, -15f, 15f), 0, default(Color), 3f);
			obj.shader = GameShaders.Armor.GetSecondaryShader(13, Main.LocalPlayer);
			obj.noGravity = true;
			obj.noLight = true;
		}
		for (int i = 0; i < 20; i++)
		{
			Dust obj2 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 107, Utils.NextFloat(Main.rand, -15f, 15f), Utils.NextFloat(Main.rand, -15f, 15f), 0, default(Color), 3f);
			obj2.noGravity = true;
			obj2.noLight = true;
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
		((ModProjectile)this).Projectile.Resize(22, 22);
		if ((((ModProjectile)this).Projectile.ai[0] == 5f || ((ModProjectile)this).Projectile.ai[0] == 6f) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int type = ModContent.ProjectileType<JavelinClusterPro>();
			float clusterType = 0f;
			if (((ModProjectile)this).Projectile.ai[0] == 6f)
			{
				clusterType = 1f;
			}
			for (int j = 0; j < 10; j++)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), type, (int)((float)((ModProjectile)this).Projectile.damage * 0.2f), 1f, ((ModProjectile)this).Projectile.owner, clusterType, 0f, 0f);
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 9f && ((ModProjectile)this).Projectile.ai[0] <= 12f)
		{
			int dustType = 31;
			int dustAlpha = 100;
			float dustScale = 1.25f;
			float liquidSize = 7f;
			Point pointCenter = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).Center);
			if (((ModProjectile)this).Projectile.ai[0] == 9f)
			{
				if (Main.netMode != 1)
				{
					Projectile projectile = ((ModProjectile)this).Projectile;
					float num = liquidSize;
					object obj3 = _003C_003EO._003C0_003E__SpreadDry;
					if (obj3 == null)
					{
						TileActionAttempt val = DelegateMethods.SpreadDry;
						_003C_003EO._003C0_003E__SpreadDry = val;
						obj3 = (object)val;
					}
					projectile.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num, (TileActionAttempt)obj3);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 10f)
			{
				dustType = 33;
				dustAlpha = 100;
				liquidSize = 5f;
				if (Main.netMode != 1)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					float num2 = liquidSize;
					object obj4 = _003C_003EO._003C1_003E__SpreadWater;
					if (obj4 == null)
					{
						TileActionAttempt val2 = DelegateMethods.SpreadWater;
						_003C_003EO._003C1_003E__SpreadWater = val2;
						obj4 = (object)val2;
					}
					projectile2.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num2, (TileActionAttempt)obj4);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 11f)
			{
				dustType = 174;
				dustAlpha = 0;
				liquidSize = 5f;
				if (Main.netMode != 1)
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					float num3 = liquidSize;
					object obj5 = _003C_003EO._003C2_003E__SpreadLava;
					if (obj5 == null)
					{
						TileActionAttempt val3 = DelegateMethods.SpreadLava;
						_003C_003EO._003C2_003E__SpreadLava = val3;
						obj5 = (object)val3;
					}
					projectile3.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num3, (TileActionAttempt)obj5);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 12f)
			{
				dustType = 153;
				dustAlpha = 125;
				liquidSize = 5f;
				if (Main.netMode != 1)
				{
					Projectile projectile4 = ((ModProjectile)this).Projectile;
					float num4 = liquidSize;
					object obj6 = _003C_003EO._003C3_003E__SpreadHoney;
					if (obj6 == null)
					{
						TileActionAttempt val4 = DelegateMethods.SpreadHoney;
						_003C_003EO._003C3_003E__SpreadHoney = val4;
						obj6 = (object)val4;
					}
					projectile4.Kill_DirtAndFluidProjectiles_RunDelegateMethodPushUpForHalfBricks(pointCenter, num4, (TileActionAttempt)obj6);
				}
			}
			for (int l = 0; l < 5; l++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), dustAlpha, default(Color), dustScale).noGravity = true;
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
