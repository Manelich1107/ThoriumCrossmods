using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Summon;

namespace ThoriumMod.Projectiles.Minions;

public class BannerPro : ThoriumProjectile
{
	public int glowFrame;

	public float fade = 1.2f;

	public Color color = new Color(0, 0, 0, 0);

	public int attackFrequency;

	public int ringRadius = 200;

	public float ringScaling = 1f;

	public bool activeBanner;

	public bool displayRing = true;

	public int BannerType => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 7;
		ThoriumCacheHandler.ProjSummonerBanner.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 66;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Minions/BannerPro_Effect2", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(texture, 1, 4, 0, glowFrame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Vector2 offSet = default(Vector2);
		((Vector2)(ref offSet))._002Ector(0f, 48f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + offSet, (Rectangle?)frame, color * 0.65f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		if (activeBanner)
		{
			texture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Minions/BannerPro_Effect", (AssetRequestMode)2).Value;
			frame = Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
			((Vector2)(ref offSet))._002Ector(-4f, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + offSet, (Rectangle?)frame, color * 0.5f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>("ThoriumMod/Textures/Circle408", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && displayRing)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, color * fade, 0f, drawOrigin, ringScaling, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.frame = BannerType;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 1f;
		activeBanner = false;
		float fadeLimit = 0.15f;
		if (fade > fadeLimit)
		{
			fade -= 0.01f;
		}
		if (BannerType == 0)
		{
			attackFrequency = 4;
			color = new Color(145, 175, 75, 50);
		}
		else if (BannerType == 1)
		{
			attackFrequency = 4;
			ringScaling = 1.15f;
			ringRadius = 240;
			color = new Color(255, 50, 50, 50);
		}
		else if (BannerType == 2)
		{
			attackFrequency = 60;
			color = new Color(50, 100, 255, 50);
		}
		else if (BannerType == 3)
		{
			displayRing = false;
			activeBanner = true;
			attackFrequency = 300;
			color = new Color(185, 80, 175, 50);
		}
		else if (BannerType == 4)
		{
			attackFrequency = 4;
			ringScaling = 1.15f;
			ringRadius = 240;
			color = new Color(240, 145, 50, 50);
		}
		else if (BannerType == 5)
		{
			attackFrequency = 4;
			ringScaling = 1.15f;
			ringRadius = 240;
			color = new Color(125, 125, 125, 50);
		}
		else if (BannerType == 6)
		{
			attackFrequency = 40;
			ringScaling = 1.15f;
			ringRadius = 240;
			color = new Color(200, 180, 75, 50);
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (target.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(ringRadius * ringRadius))
			{
				activeBanner = true;
			}
		}
		if (activeBanner)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
		}
		if (((ModProjectile)this).Projectile.ai[1] > (float)attackFrequency)
		{
			if (BannerType == 0)
			{
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					NPC target2 = Main.npc[j];
					if (target2.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)target2).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(ringRadius * ringRadius))
					{
						target2.AddBuff(ModContent.BuffType<BannerPrecision>(), 60, false);
						Dust.NewDustPerfect(((Entity)target2).Center, 163, (Vector2?)new Vector2(0f, 0f), 0, default(Color), 1.25f).noGravity = true;
					}
				}
			}
			else if (BannerType == 1)
			{
				for (int k = 0; k < Main.maxNPCs; k++)
				{
					NPC target3 = Main.npc[k];
					if (target3.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)target3).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(ringRadius * ringRadius))
					{
						target3.AddBuff(ModContent.BuffType<BannerDamage>(), 60, false);
						Dust.NewDustPerfect(((Entity)target3).Center, 90, (Vector2?)new Vector2(0f, 0f), 0, default(Color), 1.25f).noGravity = true;
					}
				}
			}
			else if (BannerType == 2)
			{
				for (int l = 0; l < Main.maxNPCs; l++)
				{
					NPC target4 = Main.npc[l];
					if (target4.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)target4).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(ringRadius * ringRadius))
					{
						target4.AddBuff(ModContent.BuffType<Slowed>(), 90, false);
						for (int m = 0; m < 10; m++)
						{
							int num6 = Dust.NewDust(((Entity)target4).position, ((Entity)target4).width, ((Entity)target4).height, 113, 0f, 0f, 100, default(Color), 1.25f);
							Main.dust[num6].noGravity = true;
							Dust obj = Main.dust[num6];
							obj.velocity *= 0.75f;
							int num7 = Main.rand.Next(-50, 51);
							int num8 = Main.rand.Next(-50, 51);
							Main.dust[num6].position.X += num7;
							Main.dust[num6].position.Y += num8;
							Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
							Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
						}
					}
				}
			}
			else if (BannerType == 3)
			{
				SoundEngine.PlaySound(ref SoundID.Item87, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				for (int n = 0; n < Main.maxProjectiles; n++)
				{
					Projectile heart = Main.projectile[n];
					if (((Entity)heart).active && heart.owner == ((Entity)player).whoAmI && heart.ai[1] == (float)((Entity)((ModProjectile)this).Projectile).whoAmI && heart.type == ModContent.ProjectileType<BannerMoraleHeartPro>())
					{
						heart.Kill();
					}
				}
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				int type = ModContent.ProjectileType<BannerMoraleHeartPro>();
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 10f, Utils.NextFloat(Main.rand, -2f, 2f), -6f, type, 0, 0f, ((ModProjectile)this).Projectile.owner, (float)((ModProjectile)this).Projectile.owner, (float)((Entity)((ModProjectile)this).Projectile).whoAmI, 0f);
				float num102 = 25f;
				for (int num103 = 0; (float)num103 < num102; num103++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num103 * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(18f, 18f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 90, 0f, 0f, 0, default(Color), 0.75f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
					Main.dust[num104].velocity = -(((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 2f);
				}
			}
			else if (BannerType == 4)
			{
				for (int num105 = 0; num105 < Main.maxNPCs; num105++)
				{
					NPC target5 = Main.npc[num105];
					if (target5.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)target5).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(ringRadius * ringRadius))
					{
						target5.AddBuff(ModContent.BuffType<BannerPower>(), 60, false);
						Dust.NewDustPerfect(((Entity)target5).Center, 174, (Vector2?)new Vector2(0f, 0f), 0, default(Color), 1.25f).noGravity = true;
					}
				}
			}
			else if (BannerType == 5)
			{
				for (int num106 = 0; num106 < Main.maxNPCs; num106++)
				{
					NPC target6 = Main.npc[num106];
					if (target6.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)target6).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(ringRadius * ringRadius))
					{
						target6.AddBuff(ModContent.BuffType<BannerBounty>(), 60, false);
						Dust.NewDustPerfect(((Entity)target6).Center, 87, (Vector2?)new Vector2(0f, 0f), 0, default(Color), 1.25f).noGravity = true;
					}
				}
			}
			else if (BannerType == 6)
			{
				for (int num107 = 0; num107 < Main.maxNPCs; num107++)
				{
					NPC target7 = Main.npc[num107];
					if (target7.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)target7).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(ringRadius * ringRadius))
					{
						target7.AddBuff(ModContent.BuffType<Stunned>(), 30, false);
						for (int num108 = 0; num108 < 5; num108++)
						{
							int num109 = Dust.NewDust(((Entity)target7).position, ((Entity)target7).width, ((Entity)target7).height, 57, 0f, 0f, 255, default(Color), 1.25f);
							Main.dust[num109].noGravity = true;
							Dust obj2 = Main.dust[num109];
							obj2.velocity *= 0.75f;
							int num110 = Main.rand.Next(-50, 51);
							int num111 = Main.rand.Next(-50, 51);
							Main.dust[num109].position.X += num110;
							Main.dust[num109].position.Y += num111;
							Main.dust[num109].velocity.X = (0f - (float)num110) * 0.075f;
							Main.dust[num109].velocity.Y = (0f - (float)num111) * 0.075f;
						}
					}
				}
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			glowFrame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (glowFrame >= 4)
		{
			glowFrame = 0;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
