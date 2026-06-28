using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Spooky.Content.Dusts;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class ForbiddenCrucifix : ModProjectile
{
	public override string Texture => "SpookyBardHealer/Items/ForbiddenCrucifix";

	public override string GlowTexture => "SpookyBardHealer/Projectiles/EyeBeam";

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 1600;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 0;
		((Entity)((ModProjectile)this).Projectile).height = 0;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.scale = 0.1f;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
		Main.EntitySpriteDraw(texture, center, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, 1f, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection == -1) ? 2 : 0), 0f);
		lightColor = Color.White;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, center, (Rectangle?)new Rectangle(0, 0, 6, texture.Height), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(0f, (float)texture.Height * 0.5f), new Vector2(1f, ((ModProjectile)this).Projectile.scale), (SpriteEffects)0, 0f);
		Vector2 offset = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation);
		if (((ModProjectile)this).Projectile.localAI[0] > 8f)
		{
			Main.EntitySpriteDraw(texture, center + offset * 6f, (Rectangle?)new Rectangle(6, 0, 1, texture.Height), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(0f, (float)texture.Height * 0.5f), new Vector2(((ModProjectile)this).Projectile.localAI[0] - 8f, ((ModProjectile)this).Projectile.scale), (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, center + offset * (6f + ((ModProjectile)this).Projectile.localAI[0]), (Rectangle?)new Rectangle(7, 0, 8, texture.Height), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(8f, (float)texture.Height * 0.5f), new Vector2(1f, ((ModProjectile)this).Projectile.scale), (SpriteEffects)0, 0f);
		return false;
	}

	public override void AI()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!((Entity)player).active || player.dead || !(player.HeldItem.ModItem is global::SpookyBardHealer.Items.ForbiddenCrucifix))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		if (((ModProjectile)this).Projectile.ai[0] < 0.2f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0.2f;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * 0.44f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.96f;
			if (player.channel)
			{
				if (((ModProjectile)this).Projectile.ai[0] < 1f && player.itemTime == 1)
				{
					((ModProjectile)this).Projectile.ai[0] += 0.2f;
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					projectile3.damage += ((ModProjectile)this).Projectile.damage / 3;
					if (((ModProjectile)this).Projectile.ai[0] >= 1f)
					{
						for (int i = 0; i < 4; i++)
						{
							ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
							{
								PositionInWorld = player.MountedCenter + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 20f,
								MovementVector = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.PI / 2f * (float)i), default(Vector2)) * 4f,
								UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Gold).X * 255f)
							}, (int?)null);
						}
					}
				}
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.ai[0] > 1f)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
		}
		if (((ModProjectile)this).Projectile.ai[1] != 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = 51;
		}
		else
		{
			float forceLifeTime = 30f + ((ModProjectile)this).Projectile.ai[0] * 20f;
			if ((float)((ModProjectile)this).Projectile.timeLeft > forceLifeTime)
			{
				((ModProjectile)this).Projectile.timeLeft = (int)forceLifeTime;
			}
		}
		player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 80f;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
		player.compositeFrontArm.rotation = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f + ((float)Math.PI / 4f - (Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity).Y - 1f) * ((float)Math.PI / 4f) * 0.2f) * (float)((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		if (((ModProjectile)this).Projectile.timeLeft > 50)
		{
			return;
		}
		player.itemTime = 2;
		player.itemAnimation = 2;
		if (((ModProjectile)this).Projectile.scale < ((ModProjectile)this).Projectile.ai[0] && ((ModProjectile)this).Projectile.timeLeft > 10)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.scale += 0.1f * ((ModProjectile)this).Projectile.ai[0];
			if (((ModProjectile)this).Projectile.scale >= ((ModProjectile)this).Projectile.ai[0])
			{
				((ModProjectile)this).Projectile.scale = ((ModProjectile)this).Projectile.ai[0];
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 10 && ((ModProjectile)this).Projectile.scale > 0.1f)
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.scale -= 0.1f * ((ModProjectile)this).Projectile.ai[0];
		}
		Vector2 offset = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation);
		if (!Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)((ModProjectile)this).Projectile).Center + offset * ((ModProjectile)this).Projectile.localAI[0], 0, 0))
		{
			while (!Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)((ModProjectile)this).Projectile).Center + offset * ((ModProjectile)this).Projectile.localAI[0], 0, 0) && ((ModProjectile)this).Projectile.localAI[0] > 0f)
			{
				((ModProjectile)this).Projectile.localAI[0] -= 1f;
			}
		}
		else
		{
			while (Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)((ModProjectile)this).Projectile).Center + offset * (1f + ((ModProjectile)this).Projectile.localAI[0]), 0, 0) && ((ModProjectile)this).Projectile.localAI[0] < 1000f)
			{
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
		}
		Vector2 velocity = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation + (Utils.NextBool(Main.rand) ? 1f : (-1f)) * ((float)Math.PI / 2f));
		Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center + offset * ((ModProjectile)this).Projectile.localAI[0], 0, 0, ModContent.DustType<GlowyDust>(), velocity.X, velocity.Y, 0, Color.Gold, 0.3f);
		obj.color = Color.Gold;
		obj.noGravity = true;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 50)
		{
			return false;
		}
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0], 40f * ((ModProjectile)this).Projectile.scale, ref point);
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
