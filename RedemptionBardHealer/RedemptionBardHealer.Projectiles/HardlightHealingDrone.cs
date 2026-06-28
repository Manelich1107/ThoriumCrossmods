using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace RedemptionBardHealer.Projectiles;

public class HardlightHealingDrone : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.timeLeft = 2;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color val = new Color(0, 160, 170);
		Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0]]).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X) ? 1 : (-1)));
		Vector2 hoverPos = ((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0]]).Center;
		hoverPos.X -= 32f * (float)((Entity)((ModProjectile)this).Projectile).direction;
		if (((ModProjectile)this).Projectile.ai[2] > 60f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y -= 0.32f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
			((ModProjectile)this).Projectile.frame = 0;
			return;
		}
		if (((ModProjectile)this).Projectile.ai[2] > 0f || ((Entity)((ModProjectile)this).Projectile).Distance(hoverPos) < 16f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, hoverPos, ((ModProjectile)this).Projectile.ai[2] / 120f + 0.5f);
			if ((((ModProjectile)this).Projectile.ai[2] += 1f) % 6f == 0f)
			{
				PlayerHelper.HealLife(Main.player[(int)((ModProjectile)this).Projectile.ai[0]], (int)((ModProjectile)this).Projectile.ai[1], (Player)null, true, true);
				PlayerHelper.GetThoriumPlayer(Main.player[(int)((ModProjectile)this).Projectile.ai[0]]).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)60, true);
				Main.player[(int)((ModProjectile)this).Projectile.ai[0]].AddBuff(ModContent.BuffType<QuickRecovery>(), 60, true, false);
				PlayerHelper.GetThoriumPlayer(Main.player[(int)((ModProjectile)this).Projectile.ai[0]]).mostRecentHeal = (int)((ModProjectile)this).Projectile.ai[1];
				PlayerHelper.GetThoriumPlayer(Main.player[(int)((ModProjectile)this).Projectile.ai[0]]).mostRecentHealer = ((ModProjectile)this).Projectile.owner;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.frame = 1;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(hoverPos - ((Entity)((ModProjectile)this).Projectile).Center) * 12f;
			((ModProjectile)this).Projectile.frame = 0;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0]]).Center - ((Entity)((ModProjectile)this).Projectile).Center);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection <= 0) ? 2 : 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), new Color(255, 255, 255, 0), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection <= 0) ? 2 : 0), 0f);
		if (((ModProjectile)this).Projectile.ai[2] <= 0f || ((ModProjectile)this).Projectile.ai[2] > 60f)
		{
			if (((ModProjectile)this).Projectile.ai[2] > 60f)
			{
				return false;
			}
			texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_SoSCrosshair", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, Main.player[(int)((ModProjectile)this).Projectile.ai[0]].MountedCenter - Main.screenPosition, (Rectangle?)null, Color.White, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			return false;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_27", (AssetRequestMode)2);
		float scanTime = ((ModProjectile)this).Projectile.ai[2] / 30f;
		for (int i = 0; i < 10; i++)
		{
			scanTime -= (float)i * 0.1f;
			if (scanTime < 0f)
			{
				scanTime = 0f;
			}
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - Main.screenPosition, (Rectangle?)null, new Color(0, 160, 170, 0) * MathHelper.SmoothStep(1f, 0f, scanTime), ((ModProjectile)this).Projectile.rotation, new Vector2(10f, (float)(texture.Height / 2)), ((ModProjectile)this).Projectile.scale * scanTime, (SpriteEffects)0, 0f);
		}
		return false;
	}
}
