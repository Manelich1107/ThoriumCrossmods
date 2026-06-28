using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Core;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AphelionSupernova : ModProjectile
{
	private const string NoisePath = "RagnarokMod/Effects/Assets/MiscNoise";

	private const int TotalDuration = 240;

	private const int RingStartFrame = 20;

	private const int RingEndFrame = 60;

	private const int EjectaEndFrame = 80;

	private const int RemnantEndFrame = 180;

	private const float MaxRingRadius = 900f;

	private const float CoreMaxRadius = 180f;

	private static readonly Color CoreFlash = new Color(220, 235, 255);

	private static readonly Color BrightCol = new Color(100, 195, 255);

	private static readonly Color DeepCol = new Color(60, 120, 255);

	private static readonly Vector3 MainColV3;

	private static readonly Vector3 DarkColV3;

	private float _spinTime;

	private Vector2 _spawnCenter;

	private bool _centerSet;

	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	private static Texture2D NoiseTexture => ModContent.Request<Texture2D>("RagnarokMod/Effects/Assets/MiscNoise", (AssetRequestMode)1).Value;

	private static Effect CoreEffect => RagnarokShaders.AphelionNovaCore.Value;

	private static Effect RingEffect => RagnarokShaders.AphelionNovaRing.Value;

	private float Timer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 245;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override void AI()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		Timer++;
		_spinTime += 0.03f;
		if (!_centerSet)
		{
			_spawnCenter = ((Entity)((ModProjectile)this).Projectile).Center;
			_centerSet = true;
		}
		((ModProjectile)this).Projectile.timeLeft = Math.Max(((ModProjectile)this).Projectile.timeLeft, 240 - (int)Timer + 2);
		if (Timer >= 20f && Timer <= 60f)
		{
			float ringT = (Timer - 20f) / 40f;
			float ringRadius = ringT * 900f;
			int size = (int)(ringRadius * 2f);
			((Entity)((ModProjectile)this).Projectile).width = size;
			((Entity)((ModProjectile)this).Projectile).height = size;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).width = 32;
			((Entity)((ModProjectile)this).Projectile).height = 32;
		}
		((Entity)((ModProjectile)this).Projectile).Center = _spawnCenter;
		float brightness = ((Timer < 60f) ? MathHelper.Lerp(0.5f, 2.5f, Timer / 60f) : MathHelper.Lerp(2.5f, 0.2f, (Timer - 60f) / 180f));
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(brightness * 0.4f, brightness * 0.75f, brightness * 1.5f));
		if (Main.netMode != 2)
		{
			SpawnParticles();
		}
		if (Timer >= 240f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	private void SpawnParticles()
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Expected O, but got Unknown
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Expected O, but got Unknown
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Expected O, but got Unknown
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected O, but got Unknown
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected O, but got Unknown
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Expected O, but got Unknown
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Expected O, but got Unknown
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Expected O, but got Unknown
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a98: Expected O, but got Unknown
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Expected O, but got Unknown
		bool photosen = CalamityClientConfig.Instance.Photosensitivity;
		if (Timer <= 20f)
		{
			float compressionT = Timer / 20f;
			float orbScale = MathHelper.Lerp(1.2f, 0.1f, compressionT);
			float inwardRadius = 180f * MathHelper.Lerp(1f, 0.3f, compressionT);
			for (int i = 0; i < 2; i++)
			{
				Vector2 spawnOffset = Utils.NextVector2CircularEdge(Main.rand, inwardRadius, inwardRadius);
				Vector2 vel = -Utils.SafeNormalize(spawnOffset, Vector2.Zero) * Utils.NextFloat(Main.rand, 6.3f, 14.400001f);
				GeneralParticleHandler.SpawnParticle((Particle)new SquishyLightParticle(_spawnCenter + spawnOffset, vel, Utils.NextFloat(Main.rand, 0.2f, 0.4f) * orbScale, Color.Lerp(BrightCol, CoreFlash, Utils.NextFloat(Main.rand)), 6, 1f, 1f, 3f, 0f), false, (GeneralDrawLayer?)null);
			}
			if (!photosen)
			{
				GeneralParticleHandler.SpawnParticle((Particle)new CustomPulse(_spawnCenter, Vector2.Zero, BrightCol * (0.3f + 0.7f * compressionT), "CalamityMod/Particles/LargeBloom", new Vector2(1f, 1f), Utils.NextFloat(Main.rand, -5f, 5f), orbScale * 1.2f, orbScale * 1.2f, 3, true, 1f, true, 1f, (SpriteEffects)0), false, (GeneralDrawLayer?)null);
			}
		}
		if ((int)Timer == 20)
		{
			if (!photosen)
			{
				GeneralParticleHandler.SpawnParticle((Particle)new CustomPulse(_spawnCenter, Vector2.Zero, CoreFlash, "CalamityMod/Particles/LargeBloom", new Vector2(1f, 1f), 0f, 4f, 3f, 18, true, 1f, true, 1f, (SpriteEffects)0), false, (GeneralDrawLayer?)null);
				GeneralParticleHandler.SpawnParticle((Particle)new CustomPulse(_spawnCenter, Vector2.Zero, BrightCol, "CalamityMod/Particles/LargeBloom", new Vector2(1f, 1f), 0f, 3.5f, 2.5f, 18, true, 1f, true, 1f, (SpriteEffects)0), false, (GeneralDrawLayer?)null);
			}
			float ringScale = 1.5f;
			for (int j = 0; j < 10; j++)
			{
				Color ringCol = Color.Lerp(BrightCol, CoreFlash, Utils.NextFloat(Main.rand));
				GeneralParticleHandler.SpawnParticle((Particle)new CustomPulse(_spawnCenter, Vector2.Zero, ringCol * 0.7f, "CalamityMod/Particles/FlameExplosion", new Vector2(1f, 1f), Utils.NextFloat(Main.rand, -20f, 20f), 0f, (4f - (float)j * 0.28f) * ringScale, 50, true, 1f, true, 1f, (SpriteEffects)0), false, (GeneralDrawLayer?)null);
			}
			float sparkSpeed = 6.3f;
			Vector2 dirX = Vector2.UnitX * sparkSpeed;
			Vector2 dirY = Vector2.UnitY * sparkSpeed;
			if (!photosen)
			{
				for (int k = 0; k < 6; k++)
				{
					float sparkScale = 0.12f + (float)k * 0.025f;
					Color sparkCol = Color.Lerp(CoreFlash, BrightCol, (float)k / 6f);
					GeneralParticleHandler.SpawnParticle((Particle)new GlowSparkParticle(_spawnCenter, dirX * ((float)k + 1f), false, 14, sparkScale, sparkCol, new Vector2(2.5f, 1.2f), true, true, 1f), false, (GeneralDrawLayer?)null);
					GeneralParticleHandler.SpawnParticle((Particle)new GlowSparkParticle(_spawnCenter, -dirX * ((float)k + 1f), false, 14, sparkScale, sparkCol, new Vector2(2.5f, 1.2f), true, true, 1f), false, (GeneralDrawLayer?)null);
					GeneralParticleHandler.SpawnParticle((Particle)new GlowSparkParticle(_spawnCenter, dirY * ((float)k + 1f), false, 14, sparkScale, sparkCol, new Vector2(2.5f, 1.2f), true, true, 1f), false, (GeneralDrawLayer?)null);
					GeneralParticleHandler.SpawnParticle((Particle)new GlowSparkParticle(_spawnCenter, -dirY * ((float)k + 1f), false, 14, sparkScale, sparkCol, new Vector2(2.5f, 1.2f), true, true, 1f), false, (GeneralDrawLayer?)null);
				}
			}
			float sparkRadius = 22.5f;
			float sparkVel = 19.8f;
			for (int l = 0; l < 20; l++)
			{
				Vector2 vel2 = Utils.NextVector2Circular(Main.rand, sparkVel, sparkVel);
				Color sparkCol2 = (Utils.NextBool(Main.rand) ? BrightCol : CoreFlash);
				GeneralParticleHandler.SpawnParticle((Particle)new GlowSparkParticle(_spawnCenter + Utils.NextVector2Circular(Main.rand, sparkRadius, sparkRadius), vel2, false, Main.rand.Next(35, 50), Utils.NextFloat(Main.rand, 0.04f, 0.09f), sparkCol2, new Vector2(0.3f, 1.5f), false, true, 1f), false, (GeneralDrawLayer?)null);
			}
			float smokeSpread = 54f;
			for (int m = 0; m < 30; m++)
			{
				Vector2 vel3 = Utils.NextVector2Circular(Main.rand, smokeSpread, smokeSpread) * Utils.NextFloat(Main.rand, 0.3f, 1f);
				GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(_spawnCenter + vel3, vel3 * 0.4f, DeepCol * 0.7f, Main.rand.Next(20, 32), Utils.NextFloat(Main.rand, 0.8f, 1.8f), 0.4f, 0f, false, 0f, false, false), false, (GeneralDrawLayer?)null);
			}
			if (((Entity)Main.LocalPlayer).Distance(_spawnCenter) < 1800f)
			{
				CalamityUtils.Calamity(Main.LocalPlayer).GeneralScreenShakePower = 10f;
			}
		}
		if (Timer > 20f && Timer <= 80f)
		{
			float ejectaT = (Timer - 20f) / 60f;
			float spawnRate = MathHelper.Lerp(4f, 1f, ejectaT);
			if (Utils.NextFloat(Main.rand) < 1f / spawnRate)
			{
				Vector2 vel4 = Utils.SafeNormalize(Utils.NextVector2Circular(Main.rand, 1f, 1f), Vector2.Zero) * Utils.NextFloat(Main.rand, 9f, 27f) * MathHelper.Lerp(1f, 0.4f, ejectaT);
				Color ejectaCol = Color.Lerp(CoreFlash, BrightCol, Utils.NextFloat(Main.rand));
				GeneralParticleHandler.SpawnParticle((Particle)new SquishyLightParticle(_spawnCenter + vel4 * 2f, vel4 * 0.3f, Utils.NextFloat(Main.rand, 0.15f, 0.35f) * (1f - ejectaT * 0.5f), ejectaCol, Main.rand.Next(25, 45), 1f, 1f, 3f, 0f), false, (GeneralDrawLayer?)null);
			}
			if (Utils.NextFloat(Main.rand) < 0.3f && !photosen)
			{
				float ringRadius = (Timer - 20f) / 40f * 900f;
				Vector2 ringEdge = _spawnCenter + Utils.NextVector2CircularEdge(Main.rand, ringRadius, ringRadius);
				GeneralParticleHandler.SpawnParticle((Particle)new GenericSparkle(ringEdge, Vector2.Zero, CoreFlash, BrightCol, Utils.NextFloat(Main.rand, 0.5f, 1.2f), 8, Utils.NextBool(Main.rand) ? 1.5f : (-1.5f), 2f, false), false, (GeneralDrawLayer?)null);
			}
		}
		if ((int)Timer == 35)
		{
			GeneralParticleHandler.SpawnParticle((Particle)new StaticPulseRing(_spawnCenter, Vector2.Zero, BrightCol * 0.35f, new Vector2(1f, 1f), 0.1f, 0.6f, 0f, 30), false, (GeneralDrawLayer?)null);
		}
		if ((int)Timer == 50)
		{
			GeneralParticleHandler.SpawnParticle((Particle)new StaticPulseRing(_spawnCenter, Vector2.Zero, BrightCol * 0.25f, new Vector2(1f, 1f), 0.1f, 0.5f, 0f, 22), false, (GeneralDrawLayer?)null);
		}
		if (Timer > 60f && Timer <= 180f)
		{
			float remnantT = (Timer - 60f) / 120f;
			if (Utils.NextFloat(Main.rand) < MathHelper.Lerp(0.5f, 0.05f, remnantT))
			{
				Vector2 vel5 = default(Vector2);
				((Vector2)(ref vel5))._002Ector(Utils.NextFloat(Main.rand, -1.2f, 1.2f), Utils.NextFloat(Main.rand, -2f, -0.5f));
				Color emberCol = Color.Lerp(BrightCol, CoreFlash, Utils.NextFloat(Main.rand)) * (1f - remnantT * 0.7f);
				GeneralParticleHandler.SpawnParticle((Particle)new SquishyLightParticle(_spawnCenter + Utils.NextVector2Circular(Main.rand, 90f, 90f), vel5, Utils.NextFloat(Main.rand, 0.08f, 0.2f), emberCol, Main.rand.Next(20, 40), 1f, 1f, 3f, 0f), false, (GeneralDrawLayer?)null);
			}
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (Timer < 20f || Timer > 60f)
		{
			return false;
		}
		float ringT = (Timer - 20f) / 40f;
		float ringRadius = ringT * 900f;
		return CalamityUtils.CircularHitboxCollision(_spawnCenter, ringRadius, targetHitbox);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<MiracleBlight>(), 300, false);
		target.AddBuff(ModContent.BuffType<Dragonfire>(), 300, false);
		target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 300, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		if (Timer <= 0f)
		{
			return false;
		}
		SpriteBatch sb = Main.spriteBatch;
		Texture2D noise = NoiseTexture;
		Vector2 center = _spawnCenter - Main.screenPosition;
		Vector2 origin = Utils.Size(noise) * 0.5f;
		float ringT = MathHelper.Clamp((Timer - 20f) / 40f, 0f, 1f);
		float fadeT = MathHelper.Clamp((Timer - 180f) / 60f, 0f, 1f);
		float instability = MathHelper.Clamp(Timer / 20f, 0f, 1f);
		float remnantFade = ((Timer < 180f) ? 1f : (1f - fadeT));
		float remnantT = MathHelper.Clamp((Timer - 60f) / 120f, 0f, 1f);
		float coreScale = ((Timer < 20f) ? MathHelper.Lerp(1f, 0.08f, instability * instability) : (MathHelper.Lerp(0.08f, 2f, remnantT) * (1f - fadeT * 0.8f)));
		float pulse = 0.5f + 0.5f * MathF.Sin((float)Main.GameUpdateCount * 0.15f);
		float coreFade = ((Timer < 20f) ? 1f : (1f - MathHelper.Clamp((Timer - 20f) / 40f, 0f, 1f)));
		if (Timer < 60f)
		{
			Effect coreEffect = CoreEffect;
			coreEffect.Parameters["globalTime"].SetValue(Main.GlobalTimeWrappedHourly);
			coreEffect.Parameters["spinTime"].SetValue(_spinTime);
			coreEffect.Parameters["instability"].SetValue(instability);
			coreEffect.Parameters["remnantFade"].SetValue(coreFade);
			coreEffect.Parameters["coreScale"].SetValue(coreScale);
			coreEffect.Parameters["mainColor"].SetValue(MainColV3);
			coreEffect.Parameters["darkerColor"].SetValue(DarkColV3);
			float coreDrawScale = 180f * coreScale / ((float)noise.Width * 0.5f);
			sb.End();
			sb.Begin((SpriteSortMode)1, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, coreEffect, Main.GameViewMatrix.TransformationMatrix);
			coreEffect.CurrentTechnique.Passes[0].Apply();
			sb.Draw(noise, center, (Rectangle?)null, Color.White, 0f, origin, coreDrawScale, (SpriteEffects)0, 0f);
		}
		if (Timer >= 20f && Timer <= 70f)
		{
			float ringOpacity = MathHelper.SmoothStep(0f, 1f, Math.Min(ringT * 4f, 1f)) * MathHelper.SmoothStep(1f, 0f, Math.Max(0f, ringT - 0.7f) / 0.3f);
			Color ringCol = Color.Lerp(CoreFlash, BrightCol, ringT);
			Effect ringEffect = RingEffect;
			ringEffect.Parameters["progress"].SetValue(ringT);
			ringEffect.Parameters["opacity"].SetValue(ringOpacity);
			ringEffect.Parameters["noiseStrength"].SetValue(0.05f + ringT * 0.03f);
			ringEffect.Parameters["spinTime"].SetValue(_spinTime);
			ringEffect.Parameters["ringColor"].SetValue(((Color)(ref ringCol)).ToVector3());
			float ringDrawScale = 900f / ((float)noise.Width * 0.5f);
			sb.End();
			sb.Begin((SpriteSortMode)1, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, ringEffect, Main.GameViewMatrix.TransformationMatrix);
			ringEffect.CurrentTechnique.Passes[0].Apply();
			sb.Draw(noise, center, (Rectangle?)null, Color.White, 0f, origin, ringDrawScale, (SpriteEffects)0, 0f);
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}

	static AphelionSupernova()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Color val = new Color(100, 195, 255);
		MainColV3 = ((Color)(ref val)).ToVector3();
		val = new Color(60, 120, 255);
		DarkColV3 = ((Color)(ref val)).ToVector3();
	}
}
