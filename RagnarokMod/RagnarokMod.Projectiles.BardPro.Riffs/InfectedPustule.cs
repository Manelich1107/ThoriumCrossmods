using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riffs;

public class InfectedPustule : BardProjectile
{
	private const int SwellTime = 60;

	private const int FireDuration = 240;

	private const int TotalLifetime = 300;

	private const float MaxPustuleScale = 2.5f;

	private const float TargetSearchRadius = 500f;

	private const int FireRate = 8;

	private int timer;

	private int fireTimer;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

	public override string Texture => "CalamityMod/Projectiles/Melee/DarkBall";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override bool? CanDamage()
	{
		return false;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		timer++;
		float time = Main.GlobalTimeWrappedHourly;
		if (timer <= 60)
		{
			float swellProgress = (float)timer / 60f;
			float baseScale = MathHelper.Lerp(0.3f, 2.5f, swellProgress);
			float throb = MathF.Sin((float)timer * 0.3f) * 0.1f * swellProgress;
			((ModProjectile)this).Projectile.scale = baseScale + throb;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += (1f - swellProgress) * 0.15f;
			if (Utils.NextBool(Main.rand, 3))
			{
				Dust seep = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width * 0.4f * ((ModProjectile)this).Projectile.scale, (float)((Entity)((ModProjectile)this).Projectile).height * 0.4f * ((ModProjectile)this).Projectile.scale), 75, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -0.5f, 0.5f), Utils.NextFloat(Main.rand, -1.5f, 0.2f)), 100, default(Color), Utils.NextFloat(Main.rand, 0.6f, 1.1f) * swellProgress);
				seep.noGravity = true;
			}
			if (Utils.NextBool(Main.rand, 5) && swellProgress > 0.3f)
			{
				Dust drip = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + new Vector2(Utils.NextFloat(Main.rand, -10f, 10f), (float)((Entity)((ModProjectile)this).Projectile).height * 0.3f * ((ModProjectile)this).Projectile.scale), 24, (Vector2?)new Vector2(0f, Utils.NextFloat(Main.rand, 1f, 2f)), 100, default(Color), 0.8f);
				drip.noGravity = false;
			}
		}
		else
		{
			float fireProgress = (float)(timer - 60) / 240f;
			((ModProjectile)this).Projectile.scale = 2.5f;
			float throb2 = MathF.Sin((float)timer * 0.2f) * 0.06f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.scale += throb2;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += 0.01f;
			int targetIndex = FindNearestEnemy();
			if (targetIndex >= 0 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				NPC target = Main.npc[targetIndex];
				fireTimer++;
				if (fireTimer >= 8)
				{
					fireTimer = 0;
					FireAtTarget(target);
				}
				if (Utils.NextBool(Main.rand, 3))
				{
					Vector2 toTarget = Utils.SafeNormalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero);
					Dust aim = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + toTarget * (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 0.5f + Utils.NextVector2Circular(Main.rand, 6f, 6f), 75, (Vector2?)(toTarget * Utils.NextFloat(Main.rand, 2f, 5f)), 80, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.3f));
					aim.noGravity = true;
				}
			}
			if (Utils.NextBool(Main.rand, 3))
			{
				int dustType = (Utils.NextBool(Main.rand) ? 75 : 24);
				Dust ambient = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f * ((ModProjectile)this).Projectile.scale, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f * ((ModProjectile)this).Projectile.scale), dustType, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -0.5f, 0.5f), Utils.NextFloat(Main.rand, -1f, 0.3f)), 120, default(Color), Utils.NextFloat(Main.rand, 0.6f, 1.2f));
				ambient.noGravity = true;
			}
			if (fireProgress > 0.85f)
			{
				float fadeRatio = (fireProgress - 0.85f) / 0.15f;
				((ModProjectile)this).Projectile.alpha = (int)(255f * fadeRatio);
				((ModProjectile)this).Projectile.scale = 2.5f * (1f - fadeRatio * 0.5f);
			}
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.05f * ((ModProjectile)this).Projectile.scale, 0.25f * ((ModProjectile)this).Projectile.scale, 0.03f * ((ModProjectile)this).Projectile.scale);
	}

	private int FindNearestEnemy()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int closest = -1;
		float closestDist = 500f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && !npc.friendly && !npc.dontTakeDamage)
			{
				float dist = Vector2.Distance(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center);
				if (dist < closestDist)
				{
					closestDist = dist;
					closest = i;
				}
			}
		}
		return closest;
	}

	private void FireAtTarget(NPC target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 toTarget = Utils.SafeNormalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero);
		float spread = MathHelper.ToRadians(Utils.NextFloat(Main.rand, -8f, 8f));
		toTarget = Utils.RotatedBy(toTarget, (double)spread, default(Vector2));
		float speed = Utils.NextFloat(Main.rand, 10f, 14f);
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + toTarget * (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 0.4f, toTarget * speed, ModContent.ProjectileType<InfectedSporeFire>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack * 0.5f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			Dust flash = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + toTarget * (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 0.5f, 75, (Vector2?)(toTarget * Utils.NextFloat(Main.rand, 3f, 7f) + Utils.NextVector2Circular(Main.rand, 1.5f, 1.5f)), 0, default(Color), Utils.NextFloat(Main.rand, 1.2f, 2f));
			flash.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch sb = Main.spriteBatch;
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Vector2 origin = Utils.Size(texture) * 0.5f;
		float time = Main.GlobalTimeWrappedHourly;
		float alpha = 1f - (float)((ModProjectile)this).Projectile.alpha / 255f;
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		float pulse = 1f + MathF.Sin(time * 4f) * 0.1f;
		float glowSize = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 3f * pulse;
		sb.Draw(pixel, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)PixelRect, new Color(20, 50, 10) * 0.1f * alpha, 0f, PixelOriginCenter, new Vector2(glowSize), (SpriteEffects)0, 0f);
		float innerSize = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 1.5f * pulse;
		sb.Draw(pixel, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)PixelRect, new Color(40, 100, 15) * 0.15f * alpha, 0f, PixelOriginCenter, new Vector2(innerSize), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(30, 80, 15) * 0.3f * alpha, ((ModProjectile)this).Projectile.rotation + 0.1f, origin, ((ModProjectile)this).Projectile.scale * 1.1f * pulse, (SpriteEffects)0, 0f);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(0.5f * alpha);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(20, 40, 10));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(80, 100, 30));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int i = 0; i < 3; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 3f + time * ((float)Math.PI * 2f) * 0.2f;
			Color dc = Color.White * 0.5f * alpha;
			((Color)(ref dc)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle) * 2f, (Rectangle?)null, dc, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.25f, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * alpha, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle nPCDeath = SoundID.NPCDeath21;
		((SoundStyle)(ref nPCDeath)).Pitch = -0.3f;
		((SoundStyle)(ref nPCDeath)).Volume = 0.7f;
		SoundEngine.PlaySound(ref nPCDeath, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 15; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 15f;
			Vector2 vel = Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 3f, 8f);
			int dustType = (Utils.NextBool(Main.rand) ? 14 : 75);
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, dustType, (Vector2?)vel, 80, default(Color), Utils.NextFloat(Main.rand, 1.2f, 2.2f));
			d.noGravity = true;
		}
		for (int j = 0; j < 8; j++)
		{
			Dust gunk = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 24, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -6f, -1f)), 100, default(Color), Utils.NextFloat(Main.rand, 1f, 1.8f));
			gunk.noGravity = false;
		}
	}
}
