using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class IrradiantExplosion : ModProjectile
{
	private int trail = 8;

	private const int Lifetime = 45;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = trail;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.oldPos = (Vector2[])(object)new Vector2[trail];
		((ModProjectile)this).Projectile.oldRot = new float[trail];
		((Entity)((ModProjectile)this).Projectile).width = 300;
		((Entity)((ModProjectile)this).Projectile).height = 300;
		((ModProjectile)this).Projectile.scale = 2f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 45;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 45;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		float progress = 1f - (float)((ModProjectile)this).Projectile.timeLeft / 45f;
		((ModProjectile)this).Projectile.scale = progress * 6f;
		int burstCount = (int)(8f * (1f - progress) + 2f);
		for (int i = 0; i < burstCount; i++)
		{
			float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			float dist = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 0.4f * Utils.NextFloat(Main.rand, 0.5f, 1f);
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * dist;
			Vector2 outVel = Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 4f, 12f) * (1f - progress);
			int dustType = (Utils.NextBool(Main.rand) ? 62 : 86);
			Dust dust = Dust.NewDustPerfect(pos, dustType, (Vector2?)outVel, 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 3f));
			dust.noGravity = true;
			dust.fadeIn = 0.4f;
		}
		if (progress < 0.5f)
		{
			for (int j = 0; j < 3; j++)
			{
				Dust spark = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 70, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 8f, 20f)), 0, default(Color), Utils.NextFloat(Main.rand, 2f, 3.5f));
				spark.noGravity = true;
			}
		}
		if (progress > 0.6f)
		{
			for (int k = 0; k < 2; k++)
			{
				float angle2 = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
				float dist2 = Utils.NextFloat(Main.rand, 100f, 200f);
				Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle2) * dist2;
				Vector2 inward = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - spawnPos, Vector2.Zero) * Utils.NextFloat(Main.rand, 5f, 12f);
				Dust dust2 = Dust.NewDustPerfect(spawnPos, 62, (Vector2?)inward, 0, default(Color), 2f);
				dust2.noGravity = true;
			}
		}
		float lightScale = (1f - progress) * ((ModProjectile)this).Projectile.scale * 0.3f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.5f * lightScale, 0.2f * lightScale, 0.8f * lightScale);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch sb = Main.spriteBatch;
		Texture2D texture = TextureAssets.Projectile[ModContent.ProjectileType<NoProj>()].Value;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Rectangle sourceRect = default(Rectangle);
		((Rectangle)(ref sourceRect))._002Ector(0, ((ModProjectile)this).Projectile.frame * frameHeight, texture.Width, frameHeight);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)texture.Width / 2f, (float)frameHeight / 2f);
		float drawScale = (float)((Entity)((ModProjectile)this).Projectile).width / (float)texture.Width * ((ModProjectile)this).Projectile.scale;
		float time = Main.GlobalTimeWrappedHourly;
		float progress = 1f - (float)((ModProjectile)this).Projectile.timeLeft / 45f;
		float alpha = 1f - progress;
		float eased = MathF.Sqrt(progress);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Texture2D glow = TextureAssets.Extra[89].Value;
		Vector2 glowOrigin = Utils.Size(glow) * 0.5f;
		float glowW = glow.Width;
		float outerSize = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 2.5f;
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(80, 20, 140) * 0.12f * alpha, 0f, glowOrigin, outerSize / glowW, (SpriteEffects)0, 0f);
		float midSize = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 1.4f;
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(160, 40, 220) * 0.18f * alpha, 0f, glowOrigin, midSize / glowW, (SpriteEffects)0, 0f);
		float coreAlpha = MathF.Pow(alpha, 2f);
		float coreSize = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 0.5f;
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(220, 160, 255) * 0.3f * coreAlpha, 0f, glowOrigin, coreSize / glowW, (SpriteEffects)0, 0f);
		float ringSize = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 1.8f + 30f * alpha;
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(200, 80, 255) * 0.25f * alpha, 0f, glowOrigin, ringSize / glowW, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)sourceRect, new Color(180, 50, 255) * alpha, ((ModProjectile)this).Projectile.rotation, origin, drawScale, (SpriteEffects)0, 0f);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(alpha * 0.9f);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(80, 10, 160));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(200, 80, 255));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		float vortexBaseScale = ((ModProjectile)this).Projectile.scale * 3f;
		for (int i = 0; i < 6; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 6f + time * ((float)Math.PI * 2f) * 0.7f;
			Color dc = Color.White * alpha * 0.8f;
			((Color)(ref dc)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle) * (5f * eased), (Rectangle?)null, dc, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, vortexBaseScale, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(alpha * 0.5f);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(200, 20, 40));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 80, 100));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		float innerScale = ((ModProjectile)this).Projectile.scale * 0.35f;
		for (int j = 0; j < 4; j++)
		{
			float angle2 = (float)Math.PI * 2f * (float)j / 4f - time * ((float)Math.PI * 2f) * 1.5f;
			Color dc2 = Color.White * alpha * 0.6f;
			((Color)(ref dc2)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle2) * 3f, (Rectangle?)null, dc2, angle2 + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, innerScale, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		return false;
	}
}
