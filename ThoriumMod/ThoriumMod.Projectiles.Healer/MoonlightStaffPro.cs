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

public class MoonlightStaffPro : ModProjectile
{
	public bool charged;

	public bool spawn;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 8;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 50;
		((Entity)((ModProjectile)this).Projectile).height = 50;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.frame == 4)
		{
			return Color.White;
		}
		return Color.White * 0.5f;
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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.4f, 0.1f, 0.4f);
		if (!spawn)
		{
			SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			spawn = true;
		}
		if (((ModProjectile)this).Projectile.frame == 4)
		{
			if (!charged)
			{
				if (!player.CheckMana(player.HeldItem, -1, true, false))
				{
					((ModProjectile)this).Projectile.Kill();
					return;
				}
				player.manaRegenDelay = (int)player.maxRegenDelay;
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
					for (int k = 0; k < 255; k++)
					{
						Player target = Main.player[k];
						if (((Entity)target).active && target != player && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 160000f)
						{
							int healAmount = (int)((float)target.statLifeMax2 * 0.05f);
							Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealNoBonus>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)healAmount, (float)((Entity)target).whoAmI, 0f);
						}
					}
				}
				float num102 = 75f;
				for (int i = 0; (float)i < num102; i++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 181, 0f, 0f, 150, default(Color), 1.25f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
					Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 15f;
				}
				charged = true;
			}
		}
		else
		{
			charged = false;
		}
		if (player.channel && !player.noItems && !player.CCed)
		{
			player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
			player.itemTime = 10;
			player.itemAnimation = 10;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
			((Entity)((ModProjectile)this).Projectile).position.Y += -70f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		}
		else if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			player.ChangeDir(1);
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			player.ChangeDir(-1);
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.frameCounter++;
		int interval = (int)(6f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		if (((ModProjectile)this).Projectile.frameCounter > interval)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 8)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		float num102 = 75f;
		for (int i = 0; (float)i < num102; i++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(25f, 25f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
			int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 31, 0f, 0f, 0, default(Color), 1.25f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
			Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 0f;
		}
	}
}
