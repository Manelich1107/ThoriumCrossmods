using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class IllumiteRocketPro : ThoriumProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__SpreadDry;

		public static TileActionAttempt _003C1_003E__SpreadWater;

		public static TileActionAttempt _003C2_003E__SpreadLava;

		public static TileActionAttempt _003C3_003E__SpreadHoney;
	}

	private const int defaultSize = 18;

	private const int VisualSpawnThreshold = 297;

	public int size = 75;

	public int explosion = -1;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 12;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		forwardRotation = true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.35f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<IlluminatedNPC>(), 180, false);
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
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = (int)(((ModProjectile)this).Projectile.ai[0] - 1f);
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			if (((ModProjectile)this).Projectile.ai[0] == 2f)
			{
				explosion = 3;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 3f)
			{
				size = 125;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 4f)
			{
				size = 125;
				explosion = 4;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 5f)
			{
				size = 100;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 6f)
			{
				size = 100;
				explosion = 3;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 7f)
			{
				size = 225;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 8f)
			{
				size = 225;
				explosion = 6;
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
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(4f, 10f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 205, 0f, 0f, 0, default(Color), 1.25f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 297)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 10f)
			{
				for (int j = 0; j < 8; j++)
				{
					Vector2 vector71 = Vector2.UnitX * -8f;
					vector71 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * (float)Math.PI / 4f), default(Vector2)) * new Vector2(4f, 8f);
					vector71 = Utils.RotatedBy(vector71, (double)(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f), default(Vector2));
					int num755 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 205, 0f, 0f, 0, default(Color), 1.25f);
					Main.dust[num755].noGravity = true;
					Main.dust[num755].position = ((Entity)((ModProjectile)this).Projectile).Center + vector71;
					Main.dust[num755].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f;
				}
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			Vector2 value18 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 8f;
			int num765 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 205, 0f, 0f, 0, default(Color), 1.25f);
			Main.dust[num765].position = ((Entity)((ModProjectile)this).Projectile).Center + value18;
			Main.dust[num765].noGravity = true;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && ((ModProjectile)this).Projectile.timeLeft <= 3)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = 255;
			((ModProjectile)this).Projectile.Resize(size, size);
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
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Expected O, but got Unknown
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Expected O, but got Unknown
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Expected O, but got Unknown
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Expected O, but got Unknown
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int i = 0; i < 15; i++)
		{
			int dustIndex = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, 0f, 0f, 100, default(Color), 1.25f);
			Dust obj = Main.dust[dustIndex];
			obj.velocity *= 1.4f;
		}
		for (int j = 0; j < 20; j++)
		{
			int dustIndex2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 205, 0f, 0f, 100, default(Color), 2f);
			Main.dust[dustIndex2].noGravity = true;
			Dust obj2 = Main.dust[dustIndex2];
			obj2.velocity *= 2f;
			dustIndex2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 205, 0f, 0f, 100, default(Color), 1.25f);
			Dust obj3 = Main.dust[dustIndex2];
			obj3.velocity *= 1f;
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
		((ModProjectile)this).Projectile.Resize(18, 18);
		if ((((ModProjectile)this).Projectile.ai[0] == 5f || ((ModProjectile)this).Projectile.ai[0] == 6f) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int type = ModContent.ProjectileType<IllumiteRocketClusterPro>();
			float clusterType = 0f;
			if (((ModProjectile)this).Projectile.ai[0] == 6f)
			{
				clusterType = 1f;
			}
			for (int k = 0; k < 3; k++)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -6f, -3f), type, (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 1f, ((ModProjectile)this).Projectile.owner, clusterType, 0f, 0f);
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 9f && ((ModProjectile)this).Projectile.ai[0] <= 12f)
		{
			int dustType = 31;
			int dustAlpha = 100;
			float dustScale = 1.25f;
			float liquidSize = 3.5f;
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
				liquidSize = 3f;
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
				liquidSize = 3f;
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
				liquidSize = 3f;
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
			for (int l = 0; l < 5; l++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), dustAlpha, default(Color), dustScale).noGravity = true;
			}
		}
		if (explosion > -1 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int explosionRadius = explosion;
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
