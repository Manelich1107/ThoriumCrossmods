using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class IrradiantRed : ModProjectile
{
	private int trail = 12;

	private const float CollisionRadius = 60f;

	private bool hasHit = false;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginLeft = new Vector2(0f, 0.5f);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = trail;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Main.projFrames[((ModProjectile)this).Type] = 4;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.oldPos = (Vector2[])(object)new Vector2[trail];
		((ModProjectile)this).Projectile.oldRot = new float[trail];
		((Entity)((ModProjectile)this).Projectile).width = 96;
		((Entity)((ModProjectile)this).Projectile).height = 96;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.knockBack = 20f;
	}

	public override void AI()
	{
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 6)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = (((ModProjectile)this).Projectile.frame + 1) % Main.projFrames[((ModProjectile)this).Type];
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile other = Main.projectile[i];
			if (!((Entity)other).active || ((Entity)other).whoAmI == ((Entity)((ModProjectile)this).Projectile).whoAmI || other.type != ModContent.ProjectileType<IrradiantBlue>() || other.owner != ((ModProjectile)this).Projectile.owner || other.ai[0] != 1f)
			{
				continue;
			}
			float dist = Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)other).Center);
			if (dist <= 60f + other.scale * 20f)
			{
				Vector2 spawnPos = (((Entity)((ModProjectile)this).Projectile).Center + ((Entity)other).Center) / 2f;
				Vector2 cursorDir = Utils.SafeNormalize(Main.MouseWorld - spawnPos, Vector2.UnitX);
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, cursorDir, ModContent.ProjectileType<IrradiantPurple>(), ((ModProjectile)this).Projectile.damage / 3 + other.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					SoundEngine.PlaySound(ref RagnarokModSounds.PurpleCharge, (Vector2?)spawnPos, (SoundUpdateCallback)null);
				}
				other.Kill();
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			Vector2 offset = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width * 0.2f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.2f);
			Dust fire = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset, 60, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.15f + Utils.NextVector2Circular(Main.rand, 1f, 1f)), 0, default(Color), Utils.NextFloat(Main.rand, 1.2f, 2f));
			fire.noGravity = true;
			fire.fadeIn = 0.5f;
		}
		if (Utils.NextBool(Main.rand, 4))
		{
			Dust spark = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 60, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.05f + new Vector2(Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, 0.5f, 2f))), 0, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.4f));
			spark.noGravity = false;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.7f, 0.15f, 0.1f);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (!hasHit)
		{
			((ModProjectile)this).Projectile.ThoriumHeal(5, 1000f, onHealEffects: true, bonusHealing: true, null, null, ((ModProjectile)this).Projectile.owner);
			hasHit = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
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
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Texture2D glow = TextureAssets.Projectile[ModContent.ProjectileType<AuricGreatscytheBolt>()].Value;
		Vector2 glowOrigin = Utils.Size(glow) * 0.5f;
		float glowW = glow.Width;
		float pulse = 1f + MathF.Sin(time * 7f) * 0.15f;
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(200, 30, 20) * 0.5f, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 1.4f * pulse / glowW, (SpriteEffects)0, 0f);
		Vector2 half = new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f;
		float glowH = glow.Height;
		float trailWidth = (float)((Entity)((ModProjectile)this).Projectile).width * 0.85f;
		Vector2 outerScale = default(Vector2);
		((Vector2)(ref outerScale))._002Ector(trailWidth / glowW, trailWidth / glowH);
		Vector2 innerScale = default(Vector2);
		((Vector2)(ref innerScale))._002Ector(trailWidth * 0.4f / glowW, trailWidth * 0.4f / glowH);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length - 1; k++)
		{
			if (!(((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero) && !(((ModProjectile)this).Projectile.oldPos[k + 1] == Vector2.Zero))
			{
				for (int sub = 0; sub < 4; sub++)
				{
					float lerpT = (float)sub / 4f;
					float t = 1f - ((float)k + lerpT) / (float)((ModProjectile)this).Projectile.oldPos.Length;
					Vector2 pos = Vector2.Lerp(((ModProjectile)this).Projectile.oldPos[k], ((ModProjectile)this).Projectile.oldPos[k + 1], lerpT) + half - Main.screenPosition;
					sb.Draw(glow, pos, (Rectangle?)null, new Color(200, 20, 10) * t * 0.7f, 0f, glowOrigin, outerScale, (SpriteEffects)0, 0f);
					sb.Draw(glow, pos, (Rectangle?)null, new Color(255, 80, 40) * t * 0.8f, 0f, glowOrigin, innerScale, (SpriteEffects)0, 0f);
				}
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(0.7f);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(200, 30, 10));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 100, 50));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int i = 0; i < 4; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 4f + time * ((float)Math.PI * 2f) * 1.2f;
			Color dc = Color.White * 0.6f;
			((Color)(ref dc)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle) * 2f, (Rectangle?)null, dc, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.35f, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 20; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 20f;
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 60, (Vector2?)(Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 3f, 8f)), 0, default(Color), 1.8f);
			d.noGravity = true;
		}
		for (int j = 0; j < 8; j++)
		{
			Dust d2 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 0, default(Color), 1f);
			d2.velocity *= 2.5f;
			d2.noGravity = false;
			d2.scale = 1.5f;
		}
	}
}
