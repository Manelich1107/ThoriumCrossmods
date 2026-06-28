using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class UnboundFantasyPro : ModProjectile
{
	public int empower;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.8f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, Color.White * 0.1f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (empower == 0)
		{
			if (Utils.NextBool(Main.rand, 6))
			{
				int num268 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(6, 10) * 0.1f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 80, default(Color), 2f);
				Dust dust50 = Main.dust[num268];
				dust50.position.X = dust50.position.X - 4f;
				Main.dust[num268].noGravity = true;
				Dust obj = Main.dust[num268];
				obj.velocity *= 0.2f;
				Main.dust[num268].velocity.Y = (0f - (float)Main.rand.Next(7, 13)) * 0.15f;
			}
			((ModProjectile)this).Projectile.frame = 0;
		}
		if (empower == 1)
		{
			if (Utils.NextBool(Main.rand, 6))
			{
				int num269 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(6, 10) * 0.1f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 80, default(Color), 1.5f);
				Dust dust51 = Main.dust[num269];
				dust51.position.X = dust51.position.X - 4f;
				Main.dust[num269].noGravity = true;
				Dust obj2 = Main.dust[num269];
				obj2.velocity *= 0.2f;
				Main.dust[num269].velocity.Y = (0f - (float)Main.rand.Next(7, 13)) * 0.15f;
			}
			((ModProjectile)this).Projectile.frame = 1;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.06f;
		}
		if (empower == 2)
		{
			if (Utils.NextBool(Main.rand, 4))
			{
				int num270 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(6, 10) * 0.1f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 80, default(Color), 1.5f);
				Dust dust52 = Main.dust[num270];
				dust52.position.X = dust52.position.X - 4f;
				Main.dust[num270].noGravity = true;
				Dust obj3 = Main.dust[num270];
				obj3.velocity *= 0.2f;
				Main.dust[num270].velocity.Y = (0f - (float)Main.rand.Next(7, 13)) * 0.15f;
			}
			((ModProjectile)this).Projectile.frame = 2;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += 0.12f;
		}
		if (empower == 3)
		{
			if (Utils.NextBool(Main.rand, 2))
			{
				int num271 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(6, 10) * 0.1f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 80, default(Color), 1.5f);
				Dust dust53 = Main.dust[num271];
				dust53.position.X = dust53.position.X - 4f;
				Main.dust[num271].noGravity = true;
				Dust obj4 = Main.dust[num271];
				obj4.velocity *= 0.2f;
				Main.dust[num271].velocity.Y = (0f - (float)Main.rand.Next(7, 13)) * 0.15f;
			}
			((ModProjectile)this).Projectile.frame = 3;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += 0.2f;
		}
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((Entity)((ModProjectile)this).Projectile).position.Y += -50f;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if ((!player.channel || player.noItems || player.CCed) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)player).velocity.X;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			player.ChangeDir(1);
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			player.ChangeDir(-1);
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		int interval = (int)(60f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		if (((ModProjectile)this).Projectile.ai[1] >= (float)interval)
		{
			if (empower < 3)
			{
				empower++;
			}
			else
			{
				((ModProjectile)this).Projectile.Kill();
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (empower == 1)
		{
			float num102 = 75f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 173, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 15f;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				for (int k = 0; k < 255; k++)
				{
					Player target = Main.player[k];
					if (((Entity)target).active && !target.dead && target.statLife < target.statLifeMax2 && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 640000f)
					{
						int healAmount = (int)((double)target.statLifeMax2 * 0.1);
						Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)healAmount, (float)((Entity)target).whoAmI, 0f);
					}
				}
			}
		}
		if (empower == 2)
		{
			float num105 = 100f;
			for (int j = 0; (float)j < num105; j++)
			{
				Vector2 vector13 = Vector2.UnitX * 0f;
				vector13 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f / num105)), default(Vector2)) * new Vector2(35f, 35f);
				vector13 = Utils.RotatedBy(vector13, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num106 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 173, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[num106].noGravity = true;
				Main.dust[num106].position = ((Entity)((ModProjectile)this).Projectile).Center + vector13;
				Main.dust[num106].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * 30f;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				for (int l = 0; l < 255; l++)
				{
					Player target2 = Main.player[l];
					if (((Entity)target2).active && !target2.dead && target2.statLife < target2.statLifeMax2 && ((Entity)target2).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 1000000f)
					{
						int healAmount2 = (int)((double)target2.statLifeMax2 * 0.3);
						Projectile.NewProjectile(source, ((Entity)target2).Center.X, ((Entity)target2).Center.Y, 0f, 0f, ModContent.ProjectileType<Heal>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)healAmount2, (float)((Entity)target2).whoAmI, 0f);
					}
				}
			}
		}
		if (empower != 3)
		{
			return;
		}
		float num107 = 125f;
		for (int m = 0; (float)m < num107; m++)
		{
			Vector2 vector14 = Vector2.UnitX * 0f;
			vector14 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)m * ((float)Math.PI * 2f / num107)), default(Vector2)) * new Vector2(40f, 40f);
			vector14 = Utils.RotatedBy(vector14, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
			int num108 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 173, 0f, 0f, 0, default(Color), 1.5f);
			Main.dust[num108].noGravity = true;
			Main.dust[num108].position = ((Entity)((ModProjectile)this).Projectile).Center + vector14;
			Main.dust[num108].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector14, Vector2.UnitY) * 45f;
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		for (int n = 0; n < 255; n++)
		{
			Player target3 = Main.player[n];
			if (((Entity)target3).active && !target3.dead && target3.statLife < target3.statLifeMax2 && ((Entity)target3).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 1440000f)
			{
				int healAmount3 = (int)((double)target3.statLifeMax2 * 0.5);
				Projectile.NewProjectile(source, ((Entity)target3).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)healAmount3, (float)((Entity)target3).whoAmI, 0f);
			}
		}
	}
}
