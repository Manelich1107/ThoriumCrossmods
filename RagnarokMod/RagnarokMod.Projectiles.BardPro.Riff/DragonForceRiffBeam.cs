using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Graphics.Primitives;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Items.BardItems.String;
using RagnarokMod.Projectiles.BardPro.String;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riff;

public class DragonForceRiffBeam : BardProjectile, ILocalizedModType, IModType
{
	private const float MaxBeamLength = 1200f;

	private const int DrawPointCount = 12;

	private const int RingCooldownMax = 20;

	private int ringCooldown = 0;

	private int inspirationDrainTimer = 0;

	private const int InspirationDrainRate = 16;

	private float beamWidth = 0f;

	private const float MaxBeamWidth = 1.5f;

	private const int ChargeUpFrames = 20;

	private const int FadeOutFrames = 12;

	private bool fadingOut = false;

	private float fadeProgress = 1f;

	private int savedDamage = -1;

	private Vector2 beamStart;

	private Vector2 beamEnd;

	private float beamLength;

	private Vector2 beamDir;

	public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 2400;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 5;
	}

	private bool OwnerIsChanneling()
	{
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		return ((Entity)owner).active && !owner.dead && !owner.noItems && !owner.CCed && owner.controlUseItem && owner.HeldItem.type == ModContent.ItemType<DragonForce>() && owner.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<DragonRiff>();
	}

	public override void AI()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		if (savedDamage == -1)
		{
			savedDamage = ((ModProjectile)this).Projectile.damage;
		}
		((ModProjectile)this).Projectile.damage = savedDamage;
		((ModProjectile)this).Projectile.penetrate = -1;
		if (!fadingOut)
		{
			if (OwnerIsChanneling())
			{
				inspirationDrainTimer++;
				if (inspirationDrainTimer >= 16)
				{
					inspirationDrainTimer = 0;
					ThoriumPlayer thoriumPlayer = owner.GetModPlayer<ThoriumPlayer>();
					if (!BardItem.ConsumeInspiration(owner, 2, true))
					{
						fadingOut = true;
					}
				}
				((ModProjectile)this).Projectile.timeLeft = 600;
				owner.itemTime = owner.HeldItem.useTime;
				owner.itemAnimation = owner.HeldItem.useAnimation;
				owner.ChangeDir((Main.MouseWorld.X > ((Entity)owner).Center.X) ? 1 : (-1));
			}
			else
			{
				fadingOut = true;
			}
		}
		if (!fadingOut && beamWidth < 1.5f)
		{
			beamWidth += 0.075f;
			if (beamWidth > 1.5f)
			{
				beamWidth = 1.5f;
			}
		}
		if (fadingOut)
		{
			fadeProgress -= 1f / 12f;
			beamWidth = 1.5f * Math.Max(fadeProgress, 0f);
			if (fadeProgress <= 0f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center;
		beamStart = ((Entity)owner).Center;
		Vector2 toMouse = Main.MouseWorld - beamStart;
		if (((Vector2)(ref toMouse)).LengthSquared() < 1f)
		{
			toMouse = Vector2.UnitX * (float)((Entity)owner).direction;
		}
		beamDir = Vector2.Normalize(toMouse);
		beamLength = Math.Min(((Vector2)(ref toMouse)).Length(), 1200f);
		beamEnd = beamStart + beamDir * beamLength;
		if (ringCooldown > 0)
		{
			ringCooldown--;
		}
		SpawnBeamParticles();
		float intensity = beamWidth / 1.5f;
		for (float d = 0f; d < beamLength; d += 50f)
		{
			Vector2 lightPos = beamStart + beamDir * d;
			Lighting.AddLight(lightPos, 1.2f * intensity, 0.5f * intensity, 0.08f * intensity);
		}
	}

	private void SpawnBeamParticles()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		float intensity = beamWidth / 1.5f;
		if (intensity < 0.15f)
		{
			return;
		}
		int particleCount = (int)(beamLength / 25f * intensity);
		Vector2 perp = default(Vector2);
		for (int i = 0; i < particleCount; i++)
		{
			if (Utils.NextBool(Main.rand, 3))
			{
				float t = Utils.NextFloat(Main.rand);
				Vector2 pos = Vector2.Lerp(beamStart, beamEnd, t);
				((Vector2)(ref perp))._002Ector(0f - beamDir.Y, beamDir.X);
				pos += perp * Utils.NextFloat(Main.rand, -30f, 30f) * intensity;
				Vector2 vel = perp * Utils.NextFloat(Main.rand, -2f, 2f) + beamDir * Utils.NextFloat(Main.rand, -1f, 3f);
				Dust fire = Dust.NewDustPerfect(pos, 6, (Vector2?)vel, 80, default(Color), Utils.NextFloat(Main.rand, 1.2f, 2.8f) * intensity);
				fire.noGravity = true;
				fire.fadeIn = 0.4f;
			}
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			float t2 = Utils.NextFloat(Main.rand, 0.05f, 0.95f);
			Vector2 pos2 = Vector2.Lerp(beamStart, beamEnd, t2);
			Vector2 perp2 = default(Vector2);
			((Vector2)(ref perp2))._002Ector(0f - beamDir.Y, beamDir.X);
			pos2 += perp2 * Utils.NextFloat(Main.rand, -20f, 20f);
			Dust smoke = Dust.NewDustPerfect(pos2, 31, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -3f, -1f)), 180, new Color(50, 25, 8), Utils.NextFloat(Main.rand, 2f, 3.5f));
			smoke.noGravity = true;
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			float t3 = Utils.NextFloat(Main.rand, 0.1f, 1f);
			Vector2 pos3 = Vector2.Lerp(beamStart, beamEnd, t3);
			Dust ember = Dust.NewDustPerfect(pos3, 6, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, 2f, 6f)), 0, default(Color), Utils.NextFloat(Main.rand, 1f, 2f));
			ember.noGravity = false;
		}
		for (int j = 0; j < 2; j++)
		{
			if (Utils.NextBool(Main.rand, 2))
			{
				Vector2 tipPos = beamEnd + Utils.NextVector2Circular(Main.rand, 20f, 20f);
				Dust spark = Dust.NewDustPerfect(tipPos, 6, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 4f, 10f)), 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 2.5f));
				spark.noGravity = true;
			}
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (beamWidth < 0.1f)
		{
			return false;
		}
		float collisionRadius = 36f * (beamWidth / 1.5f);
		float _ = 0f;
		if (Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), beamStart, beamEnd, collisionRadius, ref _))
		{
			return true;
		}
		return false;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<Dragonfire>(), 420, false);
		if (ringCooldown <= 0)
		{
			ringCooldown = 20;
			Player owner = Main.player[((ModProjectile)this).Projectile.owner];
			int ringCount = 6;
			float ringRadius = 90f;
			SoundEngine.PlaySound(ref SoundID.DD2_BetsyFireballShot, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < ringCount; i++)
			{
				float angle = (float)Math.PI * 2f * (float)i / (float)ringCount;
				Vector2 spawnPos = ((Entity)owner).Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * ringRadius;
				Vector2 velocity = Vector2.Normalize(spawnPos - ((Entity)owner).Center) * 10f;
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, velocity, ModContent.ProjectileType<DragonForcePro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			for (int j = 0; j < 30; j++)
			{
				Vector2 vel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 5f, 14f);
				Dust ring = Dust.NewDustPerfect(((Entity)owner).Center, 6, (Vector2?)vel, 0, default(Color), Utils.NextFloat(Main.rand, 1.8f, 3f));
				ring.noGravity = true;
			}
		}
	}

	internal float WidthFunction(float completionRatio, Vector2 vertexPos)
	{
		completionRatio = 1f - completionRatio;
		float intensity = beamWidth / 1.5f;
		float taper = MathHelper.Lerp(1f, 0.5f, completionRatio);
		float width = 80f * taper * intensity;
		float time = Main.GlobalTimeWrappedHourly;
		width += (float)Math.Sin(time * 11f + completionRatio * 12f) * 6f * intensity;
		width += (float)Math.Sin(time * 11f - completionRatio * 12f) * 6f * intensity;
		return Math.Max(width, 2f);
	}

	internal Color ColorFunction(float completionRatio, Vector2 vertexPos)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		completionRatio = 1f - completionRatio;
		float intensity = beamWidth / 1.5f;
		Color rootColor = default(Color);
		((Color)(ref rootColor))._002Ector(180, 50, 5);
		Color midColor = default(Color);
		((Color)(ref midColor))._002Ector(255, 130, 15);
		Color tipColor = default(Color);
		((Color)(ref tipColor))._002Ector(200, 60, 5);
		Color result = ((!(completionRatio < 0.5f)) ? Color.Lerp(midColor, tipColor, (completionRatio - 0.5f) * 2f) : Color.Lerp(rootColor, midColor, completionRatio * 2f));
		return result * intensity;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01da: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		if (beamWidth < 0.01f || beamLength < 1f)
		{
			return false;
		}
		float intensity = beamWidth / 1.5f;
		CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
		GameShaders.Misc["CalamityMod:Bordernado"].UseSaturation(-0.3f);
		GameShaders.Misc["CalamityMod:Bordernado"].UseOpacity(intensity);
		CalamityUtils.SetShaderTexture(GameShaders.Misc["CalamityMod:Bordernado"], ModContent.Request<Texture2D>("Terraria/Images/Misc/Perlin", (AssetRequestMode)2), 1);
		Vector2[] drawPoints = (Vector2[])(object)new Vector2[12];
		Vector2 perp = default(Vector2);
		((Vector2)(ref perp))._002Ector(0f - beamDir.Y, beamDir.X);
		float time = Main.GlobalTimeWrappedHourly;
		for (int i = 0; i < 12; i++)
		{
			float t = (float)i / 11f;
			Vector2 basePos = Vector2.Lerp(beamStart, beamEnd, t);
			float sway = (float)Math.Sin(time * 4f + t * 10f) * 8f * t * intensity;
			sway += (float)Math.Sin(time * 7f - t * 6f) * 5f * t * t * intensity;
			drawPoints[i] = basePos + perp * sway;
		}
		Array.Reverse(drawPoints);
		PrimitiveRenderer.RenderTrail(drawPoints, new PrimitiveSettings(new VertexWidthFunction(WidthFunction), new VertexColorFunction(ColorFunction), (VertexOffsetFunction)null, true, false, GameShaders.Misc["CalamityMod:Bordernado"], false, (ValueTuple<Vector2, Vector2>?)null, (PrimitiveTextureMode)0, 1f, 0f, (Func<float, float>)null, (PrimitiveJoinStyle)1, 4f, false, (Color?)null, (PrimitiveSmoothingType)0, 0, 0f, (PrimitiveFrameTransportMode)1, (PrimitiveTopology)1, (PrimitiveCapStyle)0), (int?)60);
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(intensity);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(220, 10, 5));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 60, 15));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int j = 0; j < 6; j++)
		{
			float angle = (float)Math.PI * 2f * (float)j / 6f + time * ((float)Math.PI * 2f) * 0.8f;
			Color drawColor = Color.White * intensity;
			((Color)(ref drawColor)).A = 0;
			Vector2 drawPosition = beamStart - Main.screenPosition + Utils.ToRotationVector2(angle) * 4f;
			float vortexScale = 1.2f * intensity;
			Main.EntitySpriteDraw(vortexNoise, drawPosition, (Rectangle?)null, drawColor, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, vortexScale, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(intensity * 0.7f);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(220, 10, 5));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 60, 15));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int k = 0; k < 4; k++)
		{
			float angle2 = (float)Math.PI * 2f * (float)k / 4f - time * ((float)Math.PI * 2f) * 1.2f;
			Color drawColor2 = Color.White * intensity * 0.8f;
			((Color)(ref drawColor2)).A = 0;
			Vector2 drawPosition2 = beamEnd - Main.screenPosition + Utils.ToRotationVector2(angle2) * 3f;
			float vortexScale2 = 0.8f * intensity;
			Main.EntitySpriteDraw(vortexNoise, drawPosition2, (Rectangle?)null, drawColor2, angle2 + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, vortexScale2, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 40; i++)
		{
			Vector2 pos = Vector2.Lerp(beamStart, beamEnd, Utils.NextFloat(Main.rand));
			Vector2 vel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 3f, 10f);
			Dust d = Dust.NewDustPerfect(pos, 6, (Vector2?)vel, 60, default(Color), Utils.NextFloat(Main.rand, 1.5f, 3f));
			d.noGravity = true;
		}
		for (int j = 0; j < 15; j++)
		{
			Vector2 pos2 = Vector2.Lerp(beamStart, beamEnd, Utils.NextFloat(Main.rand));
			Dust smoke = Dust.NewDustPerfect(pos2, 31, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 2f, 5f)), 150, new Color(50, 25, 10), Utils.NextFloat(Main.rand, 2f, 4f));
			smoke.noGravity = true;
		}
	}
}
