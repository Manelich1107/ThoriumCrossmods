using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class FractalOrb : ModProjectile, ILocalizedModType, IModType
{
	private const float MaxTier1Length = 320f;

	private const float MaxTier2Length = 160f;

	private const float MaxTier3Length = 80f;

	private const int Arms = 5;

	private const float ArmAngle = (float)Math.PI * 2f / 5f;

	private const int GrowTime1 = 20;

	private const int GrowTime2 = 20;

	private const int GrowTime3 = 20;

	private const int FadeTime = 30;

	private const int Tier3Arms = 3;

	private const float MaxPatternRadius = 560f;

	private const int IntersectCheckInterval = 3;

	private int _age = 0;

	private int _intersectTimer = 0;

	private readonly Dictionary<int, int> _hitCooldowns = new Dictionary<int, int>();

	private float _spin = 0f;

	private float Tier1Length => 320f * MathHelper.Clamp((float)_age / 20f, 0f, 1f);

	private float Tier2Length => 160f * MathHelper.Clamp((float)(_age - 20) / 20f, 0f, 1f);

	private float Tier3Length => 80f * MathHelper.Clamp((float)(_age - 20 - 20) / 20f, 0f, 1f);

	private float Alpha => MathHelper.Clamp((float)((ModProjectile)this).Projectile.timeLeft / 30f, 0f, 1f);

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 81;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		_spin += 0.04f;
		_age++;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		if (Utils.NextBool(Main.rand, 2))
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 12f, 12f), 56, (Vector2?)Vector2.Zero, 0, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.4f));
			d.noGravity = true;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.3f, 0.8f);
		List<int> keys = new List<int>(_hitCooldowns.Keys);
		foreach (int k in keys)
		{
			_hitCooldowns[k]--;
			if (_hitCooldowns[k] <= 0)
			{
				_hitCooldowns.Remove(k);
			}
		}
		_intersectTimer++;
		if (_intersectTimer < 3)
		{
			return;
		}
		_intersectTimer = 0;
		for (int n = 0; n < Main.maxNPCs; n++)
		{
			NPC npc = Main.npc[n];
			if (!((Entity)npc).active || npc.friendly || npc.dontTakeDamage || _hitCooldowns.ContainsKey(((Entity)npc).whoAmI) || Vector2.DistanceSquared(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center) > (560f + (float)((Entity)npc).width) * (560f + (float)((Entity)npc).width) || !IntersectsPattern(npc))
			{
				continue;
			}
			_hitCooldowns[((Entity)npc).whoAmI] = 10;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Player owner = Main.player[((ModProjectile)this).Projectile.owner];
				HitInfo hitInfo = npc.CalculateHitInfo(((ModProjectile)this).Projectile.damage, 1, false, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.DamageType, false, 0f);
				owner.ApplyDamageToNPC(npc, ((HitInfo)(ref hitInfo)).Damage, hitInfo.Knockback, hitInfo.HitDirection, hitInfo.Crit, (DamageClass)null, false);
				npc.AddBuff(ModContent.BuffType<Voidfrost>(), 180, false);
				if (Utils.NextFloat(Main.rand) <= 0.33f)
				{
					CalamityPlayer obj = CalamityUtils.Calamity(owner);
					obj.StratusStarburst++;
					CalamityUtils.Calamity(owner).StratusStarburstResetTimer = (int)MathHelper.Max((float)CalamityUtils.Calamity(owner).StratusStarburstResetTimer, 600f);
				}
			}
		}
	}

	private bool IntersectsPattern(NPC npc)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Rectangle npcRect = npc.getRect();
		for (int i = 0; i < 5; i++)
		{
			float baseAngle = _spin + (float)Math.PI * 2f / 5f * (float)i;
			Vector2 tip1 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(baseAngle) * Tier1Length;
			if (SegmentIntersectsRect(((Entity)((ModProjectile)this).Projectile).Center, tip1, npcRect))
			{
				return true;
			}
			for (int j = 0; j < 5; j++)
			{
				float subAngle = baseAngle + (float)Math.PI * 2f / 5f * (float)j;
				Vector2 tip2 = tip1 + Utils.ToRotationVector2(subAngle) * Tier2Length;
				if (SegmentIntersectsRect(tip1, tip2, npcRect))
				{
					return true;
				}
				float tier3AngleStep = (float)Math.PI * 2f / 3f;
				for (int k = 0; k < 3; k++)
				{
					float subSubAngle = subAngle + tier3AngleStep * (float)k;
					Vector2 tip3 = tip2 + Utils.ToRotationVector2(subSubAngle) * Tier3Length;
					if (SegmentIntersectsRect(tip2, tip3, npcRect))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static bool SegmentIntersectsRect(Vector2 a, Vector2 b, Rectangle r)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (((Rectangle)(ref r)).Contains((int)a.X, (int)a.Y) || ((Rectangle)(ref r)).Contains((int)b.X, (int)b.Y))
		{
			return true;
		}
		Vector2 tl = default(Vector2);
		((Vector2)(ref tl))._002Ector((float)((Rectangle)(ref r)).Left, (float)((Rectangle)(ref r)).Top);
		Vector2 tr = default(Vector2);
		((Vector2)(ref tr))._002Ector((float)((Rectangle)(ref r)).Right, (float)((Rectangle)(ref r)).Top);
		Vector2 bl = default(Vector2);
		((Vector2)(ref bl))._002Ector((float)((Rectangle)(ref r)).Left, (float)((Rectangle)(ref r)).Bottom);
		Vector2 br = default(Vector2);
		((Vector2)(ref br))._002Ector((float)((Rectangle)(ref r)).Right, (float)((Rectangle)(ref r)).Bottom);
		return SegmentsIntersect(a, b, tl, tr) || SegmentsIntersect(a, b, tr, br) || SegmentsIntersect(a, b, br, bl) || SegmentsIntersect(a, b, bl, tl);
	}

	private static bool SegmentsIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Vector2 ab = b - a;
		Vector2 ac = c - a;
		Vector2 ad = d - a;
		Vector2 cd = d - c;
		Vector2 ca = a - c;
		Vector2 cb = b - c;
		float d2 = Cross(ab, ac);
		float d3 = Cross(ab, ad);
		float d4 = Cross(cd, ca);
		float d5 = Cross(cd, cb);
		if (((d2 > 0f && d3 < 0f) || (d2 < 0f && d3 > 0f)) && ((d4 > 0f && d5 < 0f) || (d4 < 0f && d5 > 0f)))
		{
			return true;
		}
		return false;
	}

	private static float Cross(Vector2 a, Vector2 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return a.X * b.Y - a.Y * b.X;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch sb = Main.spriteBatch;
		Texture2D glow = TextureAssets.Projectile[ModContent.ProjectileType<AuricGreatscytheBolt>()].Value;
		Vector2 glowOrig = Utils.Size(glow) * 0.5f;
		float glowW = glow.Width;
		float glowH = glow.Height;
		float time = Main.GlobalTimeWrappedHourly;
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		float alpha = Alpha;
		float pulse = 1f + MathF.Sin(time * 6f) * 0.1f;
		DrawGlowCircle(sb, glow, glowOrig, glowW, glowH, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, new Color(60, 140, 255) * 0.9f * alpha, 40f * pulse);
		DrawGlowCircle(sb, glow, glowOrig, glowW, glowH, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, Color.White * 0.6f * alpha, 18f * pulse);
		for (int i = 0; i < 5; i++)
		{
			float baseAngle = _spin + (float)Math.PI * 2f / 5f * (float)i;
			Vector2 tip1 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(baseAngle) * Tier1Length;
			DrawLaser(sb, glow, glowOrig, glowW, glowH, ((Entity)((ModProjectile)this).Projectile).Center, tip1, new Color(40, 120, 255) * alpha, new Color(180, 220, 255) * alpha, 22f, 9f);
			DrawGlowCircle(sb, glow, glowOrig, glowW, glowH, tip1 - Main.screenPosition, new Color(120, 190, 255) * 0.9f * alpha, 28f);
			for (int j = 0; j < 5; j++)
			{
				float subAngle = baseAngle + (float)Math.PI * 2f / 5f * (float)j;
				Vector2 tip2 = tip1 + Utils.ToRotationVector2(subAngle) * Tier2Length;
				DrawLaser(sb, glow, glowOrig, glowW, glowH, tip1, tip2, new Color(20, 80, 220) * alpha, new Color(120, 180, 255) * alpha, 12f, 5f);
				DrawGlowCircle(sb, glow, glowOrig, glowW, glowH, tip2 - Main.screenPosition, new Color(80, 150, 255) * 0.7f * alpha, 16f);
				float t3AngleStep = (float)Math.PI * 2f / 3f;
				for (int k = 0; k < 3; k++)
				{
					float subSubAngle = subAngle + t3AngleStep * (float)k;
					Vector2 tip3 = tip2 + Utils.ToRotationVector2(subSubAngle) * Tier3Length;
					DrawLaser(sb, glow, glowOrig, glowW, glowH, tip2, tip3, new Color(10, 50, 180) * alpha, new Color(80, 140, 255) * alpha, 6f, 2.5f);
					DrawGlowCircle(sb, glow, glowOrig, glowW, glowH, tip3 - Main.screenPosition, new Color(60, 120, 255) * 0.5f * alpha, 9f);
				}
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}

	private static void DrawLaser(SpriteBatch sb, Texture2D glow, Vector2 glowOrig, float glowW, float glowH, Vector2 from, Vector2 to, Color outerColor, Color innerColor, float outerWidth, float innerWidth)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Vector2 diff = to - from;
		float dist = ((Vector2)(ref diff)).Length();
		if (!(dist < 0.1f))
		{
			float rot = Utils.ToRotation(diff) - (float)Math.PI / 2f;
			Vector2 mid = (from + to) * 0.5f - Main.screenPosition;
			sb.Draw(glow, mid, (Rectangle?)null, outerColor * 0.45f, rot, glowOrig, new Vector2(outerWidth / glowW, dist / glowH), (SpriteEffects)0, 0f);
			sb.Draw(glow, mid, (Rectangle?)null, innerColor * 0.7f, rot, glowOrig, new Vector2(innerWidth / glowW, dist / glowH), (SpriteEffects)0, 0f);
		}
	}

	private static void DrawGlowCircle(SpriteBatch sb, Texture2D glow, Vector2 glowOrig, float glowW, float glowH, Vector2 screenPos, Color color, float radius)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		sb.Draw(glow, screenPos, (Rectangle?)null, color, 0f, glowOrig, new Vector2(radius / glowW, radius / glowH), (SpriteEffects)0, 0f);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 30; i++)
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 56, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 3f, 9f)), 0, default(Color), Utils.NextFloat(Main.rand, 1f, 2f));
			d.noGravity = true;
		}
	}
}
