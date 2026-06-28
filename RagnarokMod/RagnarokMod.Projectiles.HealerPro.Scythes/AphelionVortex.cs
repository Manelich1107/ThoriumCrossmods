using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AphelionVortex : ModProjectile
{
	private const string NoisePath = "CalamityMod/ExtraTextures/GreyscaleGradients/EternityStreak";

	private int _fadeTimer;

	private const int FadeOutFrames = 40;

	private float _chargeProgress;

	private const float PullRadius = 400f;

	private const float PullForce = 0.8f;

	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	private static Texture2D NoiseTexture => ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/EternityStreak", (AssetRequestMode)1).Value;

	private int ParentID => (int)((ModProjectile)this).Projectile.ai[0];

	private Player owner => Main.player[((ModProjectile)this).Projectile.owner];

	private bool TryGetParent(out Projectile parent)
	{
		int id = ParentID;
		if (id < 0 || id >= Main.maxProjectiles)
		{
			parent = null;
			return false;
		}
		parent = Main.projectile[id];
		return ((Entity)parent).active && parent.type == ModContent.ProjectileType<AphelionPro>();
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			_fadeTimer++;
			((ModProjectile)this).Projectile.timeLeft = 3;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
			_chargeProgress = Math.Max(_chargeProgress - 0.025f, 0f);
			if (_fadeTimer >= 40)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		if (!TryGetParent(out var raw))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
		((ModProjectile)this).Projectile.timeLeft = 3;
		_chargeProgress = Math.Min(raw.ai[0] / 180f, 1f);
		float lum = _chargeProgress * 0.8f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(lum * 0.5f, lum * 0.2f, lum * 1.2f));
		if (Main.netMode == 1 || !(_chargeProgress > 0.4f))
		{
			return;
		}
		float pullStrength = MathHelper.Lerp(0f, 0.8f, (_chargeProgress - 0.4f) / 0.6f);
		Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPC npc = enumerator.Current;
			if (!((Entity)npc).active || npc.boss || npc.friendly)
			{
				continue;
			}
			float dist = Vector2.Distance(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center);
			if (!(dist > 400f) && !(dist < 5f))
			{
				float edgeFactor = MathHelper.Clamp(dist / 400f, 0.1f, 1f);
				Vector2 pullDir = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)npc).Center, Vector2.Zero);
				((Entity)npc).velocity = ((Entity)npc).velocity + pullDir * pullStrength * edgeFactor;
				if (((Vector2)(ref ((Entity)npc).velocity)).Length() > 8f)
				{
					((Entity)npc).velocity = Utils.SafeNormalize(((Entity)npc).velocity, Vector2.Zero) * 8f;
				}
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		float appear = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((_chargeProgress - 0.4f) / 0.15f, 0f, 1f));
		if (appear <= 0.01f)
		{
			return false;
		}
		SpriteBatch sb = Main.spriteBatch;
		Texture2D noise = NoiseTexture;
		Color primaryCol = Color.Lerp(new Color(160, 130, 180), new Color(200, 200, 255), _chargeProgress) * appear;
		Color secondaryCol = Color.Lerp(new Color(140, 110, 220), new Color(190, 240, 255), _chargeProgress) * appear;
		MiscShaderData shader = GameShaders.Misc["CalamityMod:ExoVortex"];
		sb.End();
		sb.Begin((SpriteSortMode)1, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Vector2 origin = Utils.Size(noise) * 0.5f;
		float outerScale = 2f * appear * _chargeProgress;
		DrawData outerData = default(DrawData);
		((DrawData)(ref outerData))._002Ector(noise, center, (Rectangle?)null, primaryCol * 0.8f, 0f, origin, outerScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
		Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.LinearWrap;
		shader.UseColor(primaryCol).UseSecondaryColor(secondaryCol).UseOpacity(appear * 0.95f)
			.Apply((DrawData?)outerData);
		sb.Draw(noise, center, (Rectangle?)null, primaryCol * 0.8f, 0f, origin, outerScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
		float midScale = 1.5f * appear * MathHelper.SmoothStep(0.45f, 1f, _chargeProgress);
		DrawData midData = default(DrawData);
		((DrawData)(ref midData))._002Ector(noise, center, (Rectangle?)null, primaryCol * 0.9f, 0f, origin, midScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
		Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.LinearWrap;
		shader.UseOpacity(appear * 1f).Apply((DrawData?)midData);
		sb.Draw(noise, center, (Rectangle?)null, primaryCol * 0.9f, 0f, origin, midScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
		float innerScale = 1f * appear * MathHelper.SmoothStep(0.55f, 1f, _chargeProgress);
		Color coreCol = Color.Lerp(primaryCol, Color.White * appear, 0.3f);
		DrawData innerData = default(DrawData);
		((DrawData)(ref innerData))._002Ector(noise, center, (Rectangle?)null, coreCol, 0f, origin, innerScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
		Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.LinearWrap;
		shader.UseColor(coreCol).UseOpacity(appear * 0.9f).Apply((DrawData?)innerData);
		sb.Draw(noise, center, (Rectangle?)null, coreCol, 0f, origin, innerScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
		if (_chargeProgress >= 0.95f)
		{
			float pulse = 0.5f + 0.5f * MathF.Sin((float)Main.GameUpdateCount * 0.15f);
			float flashScale = 0.25f * (0.85f + 0.15f * pulse) * appear;
			Color flashCol = Color.White * (0.7f + 0.3f * pulse) * appear;
			DrawData flashData = default(DrawData);
			((DrawData)(ref flashData))._002Ector(noise, center, (Rectangle?)null, flashCol, 0f, origin, flashScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
			Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.LinearWrap;
			shader.UseColor(flashCol).UseOpacity(appear * (0.8f + 0.2f * pulse)).Apply((DrawData?)flashData);
			sb.Draw(noise, center, (Rectangle?)null, flashCol, 0f, origin, flashScale, (SpriteEffects)(((Entity)owner).direction != -1), 0f);
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
