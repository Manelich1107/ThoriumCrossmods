using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritMod.Buffs;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Projectiles;

public class SpiritHatchet : ModProjectile
{
	public override string Texture => "SpiritBardHealer/Items/SpiritHatchet";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.06f, 0.16f, 0.22f);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (player.itemAnimation < player.itemAnimationMax / 4)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.extraUpdates = 1;
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection;
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			if (((ModProjectile)this).Projectile.timeLeft % 2 != 0)
			{
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height), 68, (Vector2?)(Utils.NextVector2Circular(Main.rand, 1f, 1f) - ((Entity)((ModProjectile)this).Projectile).velocity), 0, default(Color), ((ModProjectile)this).Projectile.scale);
				obj.noGravity = true;
				obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
			}
			return;
		}
		float animationTime = MathHelper.SmoothStep(1f, 0f, (float)player.itemAnimation / (float)player.itemAnimationMax);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		animationTime *= 2f;
		bool halfSwing = false;
		if (animationTime > 1f)
		{
			animationTime = MathHelper.SmoothStep(1f, 0f, animationTime - 1f);
			halfSwing = true;
		}
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.Lerp((float)Math.PI / 2f, 3.926991f, animationTime) * (float)((Entity)player).direction;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI * 3f / 4f * animationTime * (float)((Entity)player).direction;
		if ((float)((Entity)player).direction < 0f)
		{
			player.compositeFrontArm.rotation -= (float)Math.PI;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= (float)Math.PI;
		}
		if (halfSwing)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += (float)Math.PI / 2f * MathHelper.Lerp(1f, 0f, animationTime * 2f - 1f) * (float)((Entity)player).direction;
		}
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 20f * ((ModProjectile)this).Projectile.scale;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			int swing = (Utils.NextBool(Main.rand) ? 1 : (-1));
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)target).Center - Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Math.PI / 4f * (float)swing), default(Vector2)) * 22.6274f, ((Entity)((ModProjectile)this).Projectile).velocity, ModContent.ProjectileType<SpiritHatchetApparition>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, MathHelper.ToRadians(3.57633f) * (float)swing, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if (Utils.NextBool(Main.rand))
		{
			target.AddBuff(ModContent.BuffType<SoulBurn>(), 180, false);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 40; i++)
		{
			int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 68, 0f, -2f, 0, default(Color), 2f);
			Main.dust[d].noGravity = true;
			Main.dust[d].position.X += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			Main.dust[d].position.Y += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			if (Main.dust[d].position != ((Entity)((ModProjectile)this).Projectile).Center)
			{
				Main.dust[d].velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(Main.dust[d].position) * 6f;
			}
		}
		Color[] flareColor = (Color[])(object)new Color[4]
		{
			new Color(193, 85, 255, 0),
			new Color(51, 255, 255, 0),
			new Color(0, 186, 242, 0),
			new Color(0, 255, 102, 0)
		};
		for (int j = 0; j < 4; j++)
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
				MovementVector = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.PI / 2f * (float)j), default(Vector2)) * 4f,
				UniqueInfoPiece = (byte)(Main.rgbToHsl(flareColor[j]).X * 255f)
			}, (int?)null);
		}
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 4f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 4f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] > 0f;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[0] > 0f))
		{
			return false;
		}
		return null;
	}
}
