using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riffs;

public class StellarShootingStar : BardProjectile
{
	private Color astralRed = new Color(237, 93, 83);

	private Color astralCyan = new Color(66, 189, 181);

	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 0;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		int targetIndex = (int)((ModProjectile)this).Projectile.ai[0];
		if (targetIndex >= 0 && targetIndex < Main.maxNPCs)
		{
			NPC target = Main.npc[targetIndex];
			if (((Entity)target).active && !target.friendly)
			{
				Vector2 toTarget = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float distance = ((Vector2)(ref toTarget)).Length();
				if (distance > 50f)
				{
					((Vector2)(ref toTarget)).Normalize();
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, toTarget * 16f, 0.08f);
				}
			}
		}
		if (Utils.NextBool(Main.rand))
		{
			Color color = (Utils.NextBool(Main.rand) ? astralRed : astralCyan);
			Dust star = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.4f), 0, color, Utils.NextFloat(Main.rand, 1.6f, 3f));
			star.noGravity = true;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 24; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 12f, 12f);
			Color color = (Utils.NextBool(Main.rand) ? astralRed : astralCyan);
			Dust star = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)velocity, 0, color, Utils.NextFloat(Main.rand, 1f, 2f));
			star.noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 16; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 12f, 12f);
			Color color = (Utils.NextBool(Main.rand) ? astralRed : astralCyan);
			Dust star = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)velocity, 0, color, Utils.NextFloat(Main.rand, 0.8f, 1.5f));
			star.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch spriteBatch = Main.spriteBatch;
		Texture2D glowTexture = TextureAssets.Extra[89].Value;
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Color starColor = ((Main.GameUpdateCount % 20 < 10) ? astralRed : astralCyan);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Vector2 origin = Utils.Size(glowTexture) / 2f;
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.5f, 0f, origin, 1.5f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.5f, (float)Math.PI / 2f, origin, 1.5f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.8f, 0f, origin, 1f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.8f, (float)Math.PI / 2f, origin, 1f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, Color.White, 0f, origin, 0.5f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, Color.White, (float)Math.PI / 2f, origin, 0.5f, (SpriteEffects)0, 0f);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
