using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Items.BardItems.String;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using ReLogic.Content;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.String;

public class DragonForcePro1 : BardProjectile, ILocalizedModType, IModType
{
	private const float MaxBeamLength = 900f;

	private const int RingCooldownMax = 30;

	private int ringCooldown = 0;

	private float beamWidth = 0f;

	private const float MaxBeamWidth = 1f;

	private const int ChargeUpFrames = 15;

	private const int FadeOutFrames = 10;

	private bool fadingOut = false;

	private float fadeProgress = 1f;

	private Vector2 beamStart;

	private Vector2 beamEnd;

	private float beamLength;

	private Vector2 beamDir;

	private int inspirationDrainTimer = 0;

	private const int InspirationDrainRate = 12;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginLeft = new Vector2(0f, 0.5f);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

	private int savedDamage = -1;

	private SlotId soundSlot;

	public override string Texture => $"Terraria/Images/Projectile_{294}";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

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
		((ModProjectile)this).Projectile.localNPCHitCooldown = 6;
	}

	private bool OwnerIsChanneling()
	{
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		return ((Entity)owner).active && !owner.dead && !owner.noItems && !owner.CCed && owner.controlUseItem && owner.HeldItem.type == ModContent.ItemType<DragonForce>() && owner.GetRagnarokModPlayer().activeRiffType != RiffLoader.RiffType<DragonRiff>();
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector = ((Entity)owner).Center - Main.MouseWorld;
		Vector2 val = vector / new Vector2((float)Main.screenWidth * 0.4f, (float)Main.screenHeight * 0.4f);
		float pitcha = ((Vector2)(ref val)).Length();
		if (pitcha > 1f)
		{
			pitcha = 1f;
		}
		pitcha = pitcha * 2f - 1f;
		SoundStyle riffin = ((owner.GetRagnarokModPlayer().riffPlaying || owner.altFunctionUse == 2) ? RagnarokModSounds.none : RagnarokModSounds.dragonforce);
		ActiveSound active = default(ActiveSound);
		if (!SoundEngine.TryGetActiveSound(soundSlot, ref active) || !active.IsPlaying)
		{
			SoundStyle val2 = ((SoundStyle)(ref riffin)).WithVolumeScale((((Entity)owner).whoAmI == Main.myPlayer) ? ThoriumConfigClient.Instance.InstrumentSoundVolume : ThoriumConfigClient.Instance.OthersInstrumentSoundVolume);
			val2 = ((SoundStyle)(ref val2)).WithPitchOffset(pitcha);
			soundSlot = SoundEngine.PlaySound(ref val2, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
		}
		else
		{
			active.Pitch = pitcha;
		}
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
				((ModProjectile)this).Projectile.timeLeft = 600;
				inspirationDrainTimer++;
				if (inspirationDrainTimer >= 12)
				{
					inspirationDrainTimer = 0;
					ThoriumPlayer thoriumPlayer = owner.GetModPlayer<ThoriumPlayer>();
					if (!BardItem.ConsumeInspiration(owner, 2, true))
					{
						fadingOut = true;
					}
				}
				owner.itemTime = owner.HeldItem.useTime;
				owner.itemAnimation = owner.HeldItem.useAnimation;
				owner.ChangeDir((Main.MouseWorld.X > ((Entity)owner).Center.X) ? 1 : (-1));
			}
			else
			{
				fadingOut = true;
			}
		}
		if (!fadingOut && beamWidth < 1f)
		{
			beamWidth += 1f / 15f;
			if (beamWidth > 1f)
			{
				beamWidth = 1f;
			}
		}
		if (fadingOut)
		{
			fadeProgress -= 0.1f;
			beamWidth = 1f * Math.Max(fadeProgress, 0f);
			if (fadeProgress <= 0f)
			{
				if (active != null)
				{
					active.Stop();
				}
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
		beamLength = Math.Min(((Vector2)(ref toMouse)).Length(), 900f);
		beamEnd = beamStart + beamDir * beamLength;
		if (ringCooldown > 0)
		{
			ringCooldown--;
		}
		SpawnBeamParticles();
		float intensity = beamWidth / 1f;
		for (float d = 0f; d < beamLength; d += 60f)
		{
			Vector2 lightPos = beamStart + beamDir * d;
			Lighting.AddLight(lightPos, 0.9f * intensity, 0.35f * intensity, 0.05f * intensity);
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
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		float intensity = beamWidth / 1f;
		if (intensity < 0.2f)
		{
			return;
		}
		int particleCount = (int)(beamLength / 35f * intensity);
		Vector2 perp = default(Vector2);
		for (int i = 0; i < particleCount; i++)
		{
			if (Utils.NextBool(Main.rand, 3))
			{
				float t = Utils.NextFloat(Main.rand);
				Vector2 pos = Vector2.Lerp(beamStart, beamEnd, t);
				((Vector2)(ref perp))._002Ector(0f - beamDir.Y, beamDir.X);
				pos += perp * Utils.NextFloat(Main.rand, -18f, 18f) * intensity;
				Vector2 vel = perp * Utils.NextFloat(Main.rand, -1.5f, 1.5f) + beamDir * Utils.NextFloat(Main.rand, -0.5f, 2f);
				Dust fire = Dust.NewDustPerfect(pos, 6, (Vector2?)vel, 100, default(Color), Utils.NextFloat(Main.rand, 1f, 2.2f) * intensity);
				fire.noGravity = true;
				fire.fadeIn = 0.3f;
			}
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			float t2 = Utils.NextFloat(Main.rand, 0.1f, 0.9f);
			Vector2 pos2 = Vector2.Lerp(beamStart, beamEnd, t2);
			Vector2 perp2 = default(Vector2);
			((Vector2)(ref perp2))._002Ector(0f - beamDir.Y, beamDir.X);
			pos2 += perp2 * Utils.NextFloat(Main.rand, -15f, 15f);
			Dust smoke = Dust.NewDustPerfect(pos2, 31, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -0.5f, 0.5f), Utils.NextFloat(Main.rand, -2f, -0.5f)), 150, new Color(40, 20, 10), Utils.NextFloat(Main.rand, 1.5f, 2.5f));
			smoke.noGravity = true;
		}
		if (Utils.NextBool(Main.rand, 3))
		{
			float t3 = Utils.NextFloat(Main.rand, 0.2f, 1f);
			Vector2 pos3 = Vector2.Lerp(beamStart, beamEnd, t3);
			Dust ember = Dust.NewDustPerfect(pos3, 6, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), Utils.NextFloat(Main.rand, 1f, 4f)), 0, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.5f));
			ember.noGravity = false;
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			Vector2 tipPos = beamEnd + Utils.NextVector2Circular(Main.rand, 12f, 12f);
			Dust spark = Dust.NewDustPerfect(tipPos, 6, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 3f, 7f)), 0, default(Color), Utils.NextFloat(Main.rand, 1.2f, 2f));
			spark.noGravity = true;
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
		float collisionRadius = 20f * (beamWidth / 1f);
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
		target.AddBuff(ModContent.BuffType<Dragonfire>(), 300, false);
		if (ringCooldown <= 0)
		{
			ringCooldown = 30;
			Player owner = Main.player[((ModProjectile)this).Projectile.owner];
			int ringCount = 4;
			float ringRadius = 80f;
			SoundEngine.PlaySound(ref SoundID.DD2_BetsyFireballShot, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < ringCount; i++)
			{
				float angle = (float)Math.PI * 2f * (float)i / (float)ringCount;
				Vector2 spawnPos = ((Entity)owner).Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * ringRadius;
				Vector2 velocity = Vector2.Normalize(spawnPos - ((Entity)owner).Center) * 8f;
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, velocity, ModContent.ProjectileType<DragonForcePro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			for (int j = 0; j < 20; j++)
			{
				Vector2 vel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 4f, 10f);
				Dust ring = Dust.NewDustPerfect(((Entity)owner).Center, 6, (Vector2?)vel, 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 2.5f));
				ring.noGravity = true;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		if (beamWidth < 0.01f || beamLength < 1f)
		{
			return false;
		}
		SpriteBatch sb = Main.spriteBatch;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		float intensity = beamWidth / 1f;
		float time = (float)Main.GameUpdateCount * 0.04f;
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		float rotation = Utils.ToRotation(beamDir);
		DrawBeamLayer(sb, pixel, rotation, time, 64f * intensity, new Color(80, 20, 5) * 0.12f * intensity, 10f, 2.5f, 8f);
		DrawBeamLayer(sb, pixel, rotation, time, 40f * intensity, new Color(140, 30, 5) * 0.3f * intensity, 6f, 4f, 6f);
		DrawBeamLayer(sb, pixel, rotation, time, 22f * intensity, new Color(230, 90, 10) * 0.5f * intensity, 4f, 6f, 5f);
		DrawBeamLayer(sb, pixel, rotation, time, 10f * intensity, new Color(255, 140, 30) * 0.65f * intensity, 2f, 8f, 4f);
		CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(intensity);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(220, 10, 5));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 60, 15));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int i = 0; i < 6; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 6f + time * ((float)Math.PI * 2f) * 0.8f;
			Color drawColor = Color.White * intensity;
			((Color)(ref drawColor)).A = 0;
			Vector2 drawPosition = beamStart - Main.screenPosition + Utils.ToRotationVector2(angle) * 4f;
			float vortexScale = 0.6f * intensity;
			Main.EntitySpriteDraw(vortexNoise, drawPosition, (Rectangle?)null, drawColor, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, vortexScale, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(intensity * 0.7f);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(220, 10, 5));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 60, 15));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int j = 0; j < 4; j++)
		{
			float angle2 = (float)Math.PI * 2f * (float)j / 4f - time * ((float)Math.PI * 2f) * 1.2f;
			Color drawColor2 = Color.White * intensity * 0.8f;
			((Color)(ref drawColor2)).A = 0;
			Vector2 drawPosition2 = beamEnd - Main.screenPosition + Utils.ToRotationVector2(angle2) * 3f;
			float vortexScale2 = 0.3f * intensity;
			Main.EntitySpriteDraw(vortexNoise, drawPosition2, (Rectangle?)null, drawColor2, angle2 + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, vortexScale2, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}

	private void DrawBeamLayer(SpriteBatch sb, Texture2D pixel, float rotation, float time, float outerWidth, Color color, float waveAmplitude, float waveFrequency, float segmentStep)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		Vector2 perp = default(Vector2);
		((Vector2)(ref perp))._002Ector(0f - beamDir.Y, beamDir.X);
		for (float d = 0f; d < beamLength; d += segmentStep)
		{
			float t = d / beamLength;
			float envelope = (float)Math.Sin(t * (float)Math.PI);
			envelope = Math.Max(envelope, (1f - t) * 0.4f);
			float wobble = (float)Math.Sin(time * waveFrequency + d * 0.05f) * waveAmplitude;
			float wobble2 = (float)Math.Sin(time * waveFrequency * 1.7f - d * 0.08f) * waveAmplitude * 0.5f;
			float width = outerWidth * envelope + wobble + wobble2;
			if (width < 1f)
			{
				width = 1f;
			}
			Vector2 pos = beamStart + beamDir * d + perp * (wobble * 0.3f);
			sb.Draw(pixel, pos - Main.screenPosition, (Rectangle?)PixelRect, color, rotation, PixelOriginLeft, new Vector2(segmentStep, width), (SpriteEffects)0, 0f);
		}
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
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 25; i++)
		{
			Vector2 pos = Vector2.Lerp(beamStart, beamEnd, Utils.NextFloat(Main.rand));
			Vector2 vel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 2f, 8f);
			Dust d = Dust.NewDustPerfect(pos, 6, (Vector2?)vel, 0, default(Color), Utils.NextFloat(Main.rand, 1f, 2f));
			d.noGravity = true;
		}
	}
}
