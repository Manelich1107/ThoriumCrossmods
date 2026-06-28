using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Electronic;

public class TendrilStrike : BardProjectile, ILocalizedModType, IModType
{
	private const int TendrilCount = 7;

	private const int LifeTime = 50;

	private const float StartRadius = 120f;

	private const float BaseWidth = 10f;

	private const int SegmentsPerTendril = 12;

	private float[] angles;

	private float[] lengthMult;

	private float[] delayNorm;

	private float[] curveBias;

	private bool init;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 999;
		((ModProjectile)this).Projectile.timeLeft = 50;
	}

	private void Init()
	{
		if (!init)
		{
			init = true;
			angles = new float[7];
			lengthMult = new float[7];
			delayNorm = new float[7];
			curveBias = new float[7];
			Random rng = new Random(((Entity)((ModProjectile)this).Projectile).whoAmI * 31 + (int)((ModProjectile)this).Projectile.ai[1] * 17);
			float spacing = 0.8975979f;
			for (int i = 0; i < 7; i++)
			{
				angles[i] = spacing * (float)i + (float)(rng.NextDouble() - 0.5) * spacing * 0.5f;
				lengthMult[i] = 0.85f + (float)rng.NextDouble() * 0.3f;
				delayNorm[i] = (float)rng.NextDouble() * 0.2f;
				curveBias[i] = ((float)rng.NextDouble() - 0.5f) * 2f;
			}
		}
	}

	public override void AI()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		Init();
		int idx = (int)((ModProjectile)this).Projectile.ai[1];
		if (idx < 0 || idx >= Main.maxNPCs || !((Entity)Main.npc[idx]).active)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[idx]).Center;
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] % 2f == 0f)
		{
			float a = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			float d = Utils.NextFloat(Main.rand, 40f, 120f);
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(a) * d;
			Dust dust = Dust.NewDustDirect(pos, 1, 1, 75, 0f, 0f, 180, default(Color), 0.9f);
			dust.noGravity = true;
			dust.velocity = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - pos, Vector2.Zero) * 2f;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(39, 180, false);
		if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().redglassMonocle)
		{
			target.AddBuff(ModContent.BuffType<Charmed>(), 300, false);
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(39, 180, true, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		if (!init)
		{
			return false;
		}
		float progress = ((ModProjectile)this).Projectile.ai[0] / 50f;
		SpriteBatch sb = Main.spriteBatch;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		float fadeOut = 1f - MathHelper.Clamp((progress - 0.5f) / 0.5f, 0f, 1f);
		for (int i = 0; i < 7; i++)
		{
			float t = GetTendrilT(i, progress);
			if (!(t <= 0f))
			{
				float alpha = MathHelper.Clamp(t * 4f, 0f, 1f) * fadeOut;
				if (!(alpha <= 0.01f))
				{
					DrawSolidTendril(sb, pixel, center, i, t, progress, alpha);
				}
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, (Effect)null, Main.GameViewMatrix.ZoomMatrix);
		float pulse = 1f + 0.2f * MathF.Sin(progress * ((float)Math.PI * 2f) * 3f);
		DrawSoftGlow(sb, pixel, center, 70f * pulse, new Color(30, 180, 40) * 0.45f * fadeOut);
		DrawSoftGlow(sb, pixel, center, 40f * pulse, new Color(50, 255, 70) * 0.3f * fadeOut);
		for (int j = 0; j < 7; j++)
		{
			float t2 = GetTendrilT(j, progress);
			if (!(t2 <= 0f))
			{
				float stabT = EaseOutCubic(MathHelper.Clamp(t2 * 2.5f, 0f, 1f));
				float radius = MathHelper.Lerp(120f * lengthMult[j], 0f, stabT);
				Vector2 glowPos = center + Utils.ToRotationVector2(angles[j]) * radius;
				float glowAlpha = MathHelper.Clamp(t2 * 3f, 0f, 1f) * fadeOut * 0.4f;
				DrawSoftGlow(sb, pixel, glowPos, 25f, new Color(40, 220, 60) * glowAlpha);
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, (Effect)null, Main.GameViewMatrix.ZoomMatrix);
		return false;
	}

	private void DrawSolidTendril(SpriteBatch sb, Texture2D pixel, Vector2 center, int i, float t, float progress, float alpha)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		float stabT = EaseOutCubic(MathHelper.Clamp(t * 2.5f, 0f, 1f));
		float reach = 120f * lengthMult[i];
		float angle = angles[i];
		float curve = curveBias[i];
		Vector2 dir = Utils.ToRotationVector2(angle);
		Vector2 perp = default(Vector2);
		((Vector2)(ref perp))._002Ector(0f - dir.Y, dir.X);
		float tipDist = MathHelper.Lerp(reach, -10f, stabT);
		float baseDist = reach + 15f;
		float writhe = MathF.Sin(progress * (float)Math.PI * 4f + (float)i * 2.1f) * 6f * (1f - stabT * 0.7f);
		Vector2 p0 = center + dir * baseDist;
		Vector2 p3 = center + dir * tipDist;
		Vector2 p4 = center + dir * (baseDist * 0.65f) + perp * (curve * 30f + writhe);
		Vector2 p5 = center + dir * (tipDist + reach * 0.3f) + perp * (curve * 15f - writhe * 0.5f);
		Vector2[] points = (Vector2[])(object)new Vector2[12];
		for (int s = 0; s < 12; s++)
		{
			points[s] = CubicBezier(p0, p4, p5, p3, (float)s / 11f);
		}
		Color black = new Color(6, 6, 8) * alpha;
		Color darkCore = new Color(2, 2, 3) * alpha;
		for (int j = 0; j < 11; j++)
		{
			float st = (float)j / 11f;
			float nextSt = (float)(j + 1) / 11f;
			float widthHere = 10f * Taper(st) * alpha;
			float widthNext = 10f * Taper(nextSt) * alpha;
			float avgWidth = (widthHere + widthNext) * 0.5f;
			if (!(avgWidth < 0.4f))
			{
				Vector2 segDir = points[j + 1] - points[j];
				float segLen = ((Vector2)(ref segDir)).Length();
				if (!(segLen < 0.1f))
				{
					float rot = Utils.ToRotation(segDir);
					Vector2 mid = (points[j] + points[j + 1]) * 0.5f;
					sb.Draw(pixel, mid, (Rectangle?)new Rectangle(0, 0, 1, 1), black, rot, new Vector2(0.5f), new Vector2(segLen + 1f, avgWidth), (SpriteEffects)0, 0f);
					sb.Draw(pixel, mid, (Rectangle?)new Rectangle(0, 0, 1, 1), darkCore, rot, new Vector2(0.5f), new Vector2(segLen + 1f, avgWidth * 0.4f), (SpriteEffects)0, 0f);
				}
			}
		}
		bool flag = true;
		Vector2 tipDir = points[11] - points[10];
		float tipLen = ((Vector2)(ref tipDir)).Length();
		if (tipLen > 0.5f)
		{
			sb.Draw(pixel, points[11], (Rectangle?)new Rectangle(0, 0, 1, 1), black, Utils.ToRotation(tipDir), new Vector2(1f, 0.5f), new Vector2(tipLen * 0.7f, 1.5f * alpha), (SpriteEffects)0, 0f);
		}
	}

	private static float Taper(float t)
	{
		if (t < 0.3f)
		{
			return 1f;
		}
		return MathHelper.Lerp(1f, 0f, (t - 0.3f) / 0.7f);
	}

	private float GetTendrilT(int index, float overallProgress)
	{
		float delay = delayNorm[index];
		if (overallProgress < delay)
		{
			return 0f;
		}
		return (overallProgress - delay) / (1f - delay);
	}

	private static Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		float u = 1f - t;
		return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
	}

	private void DrawSoftGlow(SpriteBatch sb, Texture2D pixel, Vector2 pos, float size, Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		for (int layer = 0; layer < 4; layer++)
		{
			float scale = size * (1f + (float)layer * 0.6f) / (float)pixel.Width;
			Color c = color * (0.2f / (1f + (float)layer * 0.8f));
			sb.Draw(pixel, pos, (Rectangle?)new Rectangle(0, 0, 1, 1), c, 0f, new Vector2(0.8f), scale, (SpriteEffects)0, 0f);
		}
	}

	private static float EaseOutCubic(float t)
	{
		return 1f - MathF.Pow(1f - MathHelper.Clamp(t, 0f, 1f), 3f);
	}
}
