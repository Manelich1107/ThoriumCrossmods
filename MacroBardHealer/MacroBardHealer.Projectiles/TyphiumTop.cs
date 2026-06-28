using System;
using MacroBardHealer.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MacroBardHealer.Projectiles;

public class TyphiumTop : ModProjectile
{
	public override string Texture => "MacroBardHealer/Items/TyphiumTop";

	public override string GlowTexture => "Terraria/Images/Projectile_657";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		((ModProjectile)this).Projectile.timeLeft = 480;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.22f;
		if (((ModProjectile)this).Projectile.timeLeft <= 180)
		{
			float toppleProgress = (float)Math.Sin((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 18f) * (1f - (float)((ModProjectile)this).Projectile.timeLeft / 180f);
			((ModProjectile)this).Projectile.rotation = MathHelper.ToRadians(60f) * toppleProgress;
			((Entity)((ModProjectile)this).Projectile).velocity.X += toppleProgress * 0.4f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Rectangle hitbox = ((Entity)target).Hitbox;
		if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox))
		{
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.1f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X *= -0.8f;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X += (float)Math.Sign(((Entity)target).Center.X - ((Entity)((ModProjectile)this).Projectile).Center.X) * 4f;
			}
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (oldVelocity.X != ((Entity)((ModProjectile)this).Projectile).velocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = (0f - oldVelocity.X) * 0.8f;
		}
		if (oldVelocity.Y > ((Entity)((ModProjectile)this).Projectile).velocity.Y)
		{
			if (((ModProjectile)this).Projectile.ai[0] < 100f)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Bottom, 278, (Vector2?)(-Utils.RotatedBy(Vector2.UnitY, (double)Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f), default(Vector2)) * 8f), 128, new Color(208, 21, 73, 0), ((ModProjectile)this).Projectile.scale * 0.5f).noGravity = true;
		}
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		bool canHit = ((Rectangle)(ref targetHitbox)).Intersects(projHitbox);
		if (!canHit)
		{
			for (int k = ((((ModProjectile)this).Projectile.timeLeft <= 180) ? (180 - ((ModProjectile)this).Projectile.timeLeft) : 0); (float)k < ((ModProjectile)this).Projectile.ai[0]; k++)
			{
				float scalar = ((ModProjectile)this).Projectile.scale * (0.08f + (float)k * 0.08f);
				canHit |= ((Rectangle)(ref targetHitbox)).Intersects(new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X - scalar * 30f), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y - (float)k * 0.08f * (float)k - scalar * 30f), (int)(scalar * 60f), (int)(scalar * 60f)));
				if (canHit)
				{
					break;
				}
			}
		}
		return canHit;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 10; i++)
		{
			Vector2 dustVelocity = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.05f;
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + dustVelocity, ModContent.DustType<TyphiumDust>(), (Vector2?)dustVelocity, 128, default(Color), Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale).noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Bottom - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(texture.Width / 2), (float)texture.Height), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		if (((ModProjectile)this).Projectile.ai[0] <= 0f)
		{
			return false;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		lightColor = new Color(172, 17, 62, 0);
		for (int k = ((((ModProjectile)this).Projectile.timeLeft <= 180) ? (180 - ((ModProjectile)this).Projectile.timeLeft) : 0); (float)k < ((ModProjectile)this).Projectile.ai[0]; k++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + new Vector2((float)Math.Sin(Main.GlobalTimeWrappedHourly * (float)Math.PI) * (3f + (float)k * 0.1f), (float)(-k) * 0.08f * (float)k) - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) + (float)k * ((float)Math.PI / 4f) * 0.5f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * (0.08f + (float)k * 0.08f), (SpriteEffects)(k % 2 == 0), 0f);
		}
		return false;
	}
}
