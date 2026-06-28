using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritBardHealer.Items;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Projectiles;

public class BolatilusShells : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void AI()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.2f;
			if (((ModProjectile)this).Projectile.rotation > (float)Math.PI)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.rotation -= (float)Math.PI;
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			else if (((ModProjectile)this).Projectile.rotation < -(float)Math.PI)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.rotation += (float)Math.PI;
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation - (float)((Entity)((ModProjectile)this).Projectile).direction * 0.1f) * new Vector2(24f, 8f);
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset, 68, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale).noGravity = true;
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - offset, 68, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale).noGravity = true;
			}
			((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead || !((Entity)player).active || !(player.HeldItem.ModItem is global::SpiritBardHealer.Items.BolatilusShells))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
		player.compositeFrontArm.rotation = ((float)Math.Sin((float)player.itemAnimation * (float)Math.PI / (float)player.itemAnimationMax) * ((float)Math.PI / 2f) - 3.926991f) * (float)((Entity)player).direction;
		((ModProjectile)this).Projectile.rotation = (float)player.itemAnimation * ((float)Math.PI * -2f) / (float)player.itemAnimationMax * (float)((Entity)player).direction + (float)(((Entity)player).direction - 1) * ((float)Math.PI / 2f);
		if (player.itemAnimation <= 0)
		{
			if (((ModProjectile)this).Projectile.damage < ((ModProjectile)this).Projectile.originalDamage * 5)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.damage += ((ModProjectile)this).Projectile.originalDamage;
				if (((ModProjectile)this).Projectile.damage >= ((ModProjectile)this).Projectile.originalDamage * 5)
				{
					SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					for (int j = 0; j < 4; j++)
					{
						ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
						{
							PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
							MovementVector = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.PI / 2f * (float)j), default(Vector2)) * 4f,
							UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Cyan).X * 255f)
						}, (int?)null);
					}
				}
			}
			SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			player.itemAnimation = player.itemAnimationMax;
		}
		else if (player.itemAnimation == player.itemAnimation / 2)
		{
			SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
		Projectile projectile5 = ((ModProjectile)this).Projectile;
		projectile5.timeLeft++;
		if (!player.channel && player.itemAnimation <= player.itemAnimationMax / 2 && ((Entity)player).whoAmI == Main.myPlayer)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.damage >= ((ModProjectile)this).Projectile.originalDamage * 5)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 2f)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit2, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Vector2 offset = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * new Vector2(24f, 8f);
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), ((Entity)((ModProjectile)this).Projectile).Center + offset, Vector2.Zero, ModContent.ProjectileType<BolatilusVolatileExplosion>(), ((ModProjectile)this).Projectile.damage / 2, ((ModProjectile)this).Projectile.knockBack * 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), ((Entity)((ModProjectile)this).Projectile).Center - offset, Vector2.Zero, ModContent.ProjectileType<BolatilusVolatileExplosion>(), ((ModProjectile)this).Projectile.damage / 2, ((ModProjectile)this).Projectile.knockBack * 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		Vector2 offset = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * new Vector2(24f, 8f);
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center + offset, ((Entity)((ModProjectile)this).Projectile).Center - offset, (float)((Entity)((ModProjectile)this).Projectile).width, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Texture2D stringTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_String", (AssetRequestMode)2);
		Vector2 center = Main.screenPosition;
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			center = ((Entity)((ModProjectile)this).Projectile).Center - center;
			Vector2 offset = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * new Vector2(24f, 8f);
			Main.EntitySpriteDraw(stringTexture, center, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, Utils.ToRotation(offset) - (float)Math.PI / 2f, new Vector2(2f, 1f), new Vector2(1f, ((Vector2)(ref offset)).Length()) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(stringTexture, center, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, Utils.ToRotation(offset) + (float)Math.PI / 2f, new Vector2(2f, 1f), new Vector2(1f, ((Vector2)(ref offset)).Length()) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center - offset, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection == -1) ? (texture.Width - 5) : 5), 3f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
			Main.EntitySpriteDraw(glowTexture, center - offset, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection == -1) ? (texture.Width - 5) : 5), 3f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
			Main.EntitySpriteDraw(texture, center + offset, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection + 1), new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection == -1) ? (texture.Width - 5) : 5), 3f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
			Main.EntitySpriteDraw(glowTexture, center + offset, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection + 1), new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection == -1) ? (texture.Width - 5) : 5), 3f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
			return false;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - center;
		for (int i = 0; i < 2; i++)
		{
			float rotation = ((ModProjectile)this).Projectile.rotation - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 4f) * 0.4f * (float)i;
			Vector2 offset2 = new Vector2(24f, 16f) * ((float)i * 0.5f + 0.5f);
			Vector2 val = center;
			Color val2 = Color.White * ((ModProjectile)this).Projectile.Opacity;
			float num = Utils.ToRotation(Utils.ToRotationVector2(rotation) * offset2) - (float)Math.PI / 2f;
			Vector2 val3 = new Vector2(2f, 1f);
			Vector2 val4 = Utils.ToRotationVector2(rotation) * offset2;
			Main.EntitySpriteDraw(stringTexture, val, (Rectangle?)null, val2, num, val3, new Vector2(1f, ((Vector2)(ref val4)).Length()) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center - Utils.ToRotationVector2(rotation) * offset2, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection == -1) ? (texture.Width - 5) : 5), 3f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
			Main.EntitySpriteDraw(glowTexture, center - Utils.ToRotationVector2(rotation) * offset2, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection == -1) ? (texture.Width - 5) : 5), 3f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] != 0f;
	}
}
