using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.String;

public class ShredderPro : BardProjectile
{
	private enum Phase
	{
		Extending,
		Holding,
		Retracting,
		Dead
	}

	private const int SegmentCount = 14;

	private const float MaxTendrilLength = 600f;

	private Phase currentPhase = Phase.Extending;

	private const int ExtendFrames = 12;

	private const int HoldFrames = 8;

	private const int RetractFrames = 18;

	private float progress = 0f;

	private int holdTimer = 0;

	private float seed;

	private bool initialized = false;

	private Vector2[] segmentPositions = (Vector2[])(object)new Vector2[15];

	private float[] segmentThicknesses = new float[15];

	private int activeSegmentCount = 0;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override string Texture => $"Terraria/Images/Item_{836}";

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 6;
		((Entity)((ModProjectile)this).Projectile).height = 6;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override void AI()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		if (!initialized)
		{
			if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().activeRiffType != RiffLoader.RiffType<ShredderRiff>())
			{
				SoundStyle val = SoundID.Item88;
				val = ((SoundStyle)(ref val)).WithPitchOffset(1.2f);
				val = ((SoundStyle)(ref val)).WithVolumeScale(0.4f);
				SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			seed = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			initialized = true;
		}
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center;
		switch (currentPhase)
		{
		case Phase.Extending:
			progress += 1f / 12f;
			if (progress >= 1f)
			{
				progress = 1f;
				currentPhase = Phase.Holding;
				holdTimer = 8;
			}
			break;
		case Phase.Holding:
			holdTimer--;
			if (holdTimer <= 0)
			{
				currentPhase = Phase.Retracting;
			}
			break;
		case Phase.Retracting:
			progress -= 1f / 18f;
			if (progress <= 0f)
			{
				progress = 0f;
				currentPhase = Phase.Dead;
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			break;
		}
		BuildSegments();
		if (activeSegmentCount > 1 && Utils.NextBool(Main.rand, 3))
		{
			Vector2 tipPos = segmentPositions[activeSegmentCount - 1];
			Dust drip = Dust.NewDustPerfect(tipPos, 5, (Vector2?)(Vector2.UnitY * Utils.NextFloat(Main.rand, 1f, 3f)), 0, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.5f));
			drip.noGravity = false;
		}
	}

	private void BuildSegments()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		Vector2 targetWorld = default(Vector2);
		((Vector2)(ref targetWorld))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		Vector2 rootPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 toTarget = targetWorld - rootPos;
		float totalDistance = ((Vector2)(ref toTarget)).Length();
		if (totalDistance < 1f)
		{
			toTarget = Vector2.UnitX;
		}
		totalDistance = Math.Min(totalDistance, 600f);
		float dynamicSpacing = totalDistance / 14f;
		float distanceFactor = totalDistance / 600f;
		Vector2 baseDir = Vector2.Normalize(toTarget);
		Vector2 perpDir = default(Vector2);
		((Vector2)(ref perpDir))._002Ector(0f - baseDir.Y, baseDir.X);
		float easedProgress = EaseOutQuart(progress);
		float time = (float)Main.GameUpdateCount * 0.025f;
		segmentPositions[0] = rootPos;
		segmentThicknesses[0] = 30f * easedProgress;
		activeSegmentCount = 1;
		Vector2 prevPos = rootPos;
		for (int i = 0; i < 14; i++)
		{
			float t = (float)(i + 1) / 14f;
			if (t > easedProgress)
			{
				break;
			}
			float lateralWave = (float)Math.Sin(time * 2f + seed + (float)i * 0.5f) * 15f * t * distanceFactor;
			float flutter = (float)Math.Sin(time * 3.5f - seed + (float)i * 0.7f) * 8f * t * t * distanceFactor;
			float retractFlail = 0f;
			if (currentPhase == Phase.Retracting)
			{
				retractFlail = (float)Math.Sin(time * 5f + (float)i * 1.2f) * 20f * (1f - progress) * t * distanceFactor;
			}
			float totalLateral = (lateralWave + flutter + retractFlail) * easedProgress;
			float jitterX = (float)Math.Sin((seed + (float)i) * 17.3f) * 2f * easedProgress;
			float jitterY = (float)Math.Cos((seed + (float)i) * 23.7f) * 2f * easedProgress;
			Vector2 segPos = prevPos + baseDir * dynamicSpacing * easedProgress + perpDir * totalLateral + new Vector2(jitterX, jitterY);
			float baseThickness = MathHelper.Lerp(28f, 6f, t);
			float lumpVariation = (float)Math.Sin((seed + (float)i) * 11.4f) * 3f;
			float thickness = (baseThickness + lumpVariation) * easedProgress;
			segmentPositions[activeSegmentCount] = segPos;
			segmentThicknesses[activeSegmentCount] = thickness;
			activeSegmentCount++;
			prevPos = segPos;
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (currentPhase == Phase.Retracting || currentPhase == Phase.Dead)
		{
			return false;
		}
		Vector2 targetCenter = Utils.ToVector2(((Rectangle)(ref targetHitbox)).Center);
		float targetRadius = (float)(targetHitbox.Width + targetHitbox.Height) * 0.25f;
		for (int s = 0; s < activeSegmentCount - 1; s++)
		{
			float radius = (segmentThicknesses[s] + segmentThicknesses[s + 1]) * 0.25f;
			float hitDist = radius + targetRadius;
			if (DistanceToSegment(targetCenter, segmentPositions[s], segmentPositions[s + 1]) < hitDist)
			{
				return true;
			}
		}
		return false;
	}

	private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Vector2 ab = b - a;
		float abLenSq = ((Vector2)(ref ab)).LengthSquared();
		if (abLenSq < 0.001f)
		{
			return Vector2.Distance(p, a);
		}
		float t = MathHelper.Clamp(Vector2.Dot(p - a, ab) / abLenSq, 0f, 1f);
		Vector2 closest = a + ab * t;
		return Vector2.Distance(p, closest);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch spriteBatch = Main.spriteBatch;
		Texture2D fleshTexture = TextureAssets.Item[836].Value;
		float easedProgress = EaseOutQuart(progress);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		for (int s = 0; s < activeSegmentCount - 1; s++)
		{
			Vector2 posA = segmentPositions[s];
			Vector2 posB = segmentPositions[s + 1];
			float t = (float)s / 14f;
			float alpha = (1f - t * 0.3f) * easedProgress;
			Color fleshColor = Color.Lerp(new Color(160, 20, 20), new Color(100, 10, 10), t) * alpha;
			Vector2 diff = posB - posA;
			float rotation = Utils.ToRotation(diff);
			float distance = ((Vector2)(ref diff)).Length();
			float thickness = (segmentThicknesses[s] + segmentThicknesses[s + 1]) * 0.5f;
			float step = Math.Max(thickness * 0.35f, 6f);
			for (float d = 0f; d < distance; d += step)
			{
				Vector2 pos = posA + diff * (d / distance);
				float scale = thickness / (float)fleshTexture.Width;
				spriteBatch.Draw(fleshTexture, pos - Main.screenPosition, (Rectangle?)null, fleshColor, rotation, Utils.Size(fleshTexture) / 2f, scale, (SpriteEffects)0, 0f);
			}
		}
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}

	private static float EaseOutQuart(float t)
	{
		t = MathHelper.Clamp(t, 0f, 1f);
		float inv = 1f - t;
		return 1f - inv * inv * inv * inv;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().activeRiffType != RiffLoader.RiffType<ShredderRiff>())
		{
			SoundEngine.PlaySound(ref SoundID.Item70, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		for (int i = 0; i < 40; i++)
		{
			float speed = Utils.NextFloat(Main.rand, 3f, 12f);
			Vector2 velocity = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * speed;
			Dust blood = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 5, (Vector2?)velocity, 0, default(Color), Utils.NextFloat(Main.rand, 1.2f, 3f));
			blood.noGravity = Utils.NextBool(Main.rand);
		}
	}
}
