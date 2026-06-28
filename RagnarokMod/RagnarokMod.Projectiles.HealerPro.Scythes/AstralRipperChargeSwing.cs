using System;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AstralRipperChargeSwing : ModProjectile, ILocalizedModType, IModType
{
	private const int MaxCharge = 180;

	private const int SwingDuration = 25;

	private const float ArmLength = 72f;

	private const float SweepArc = 4.712389f;

	private const float WindupEnd = 0.28f;

	private const float FollowthroughStart = 0.82f;

	private bool chargedSwing = false;

	private bool playedFullChargeSound = false;

	private float PercentCharge = 0f;

	public override string Texture => "RagnarokMod/Items/HealerItems/Scythes/AstralRipper";

	private bool IsCharging => ((ModProjectile)this).Projectile.localAI[0] == 0f;

	private bool CanHit
	{
		get
		{
			return ((ModProjectile)this).Projectile.friendly;
		}
		set
		{
			((ModProjectile)this).Projectile.friendly = value;
		}
	}

	private int StarCount => 3 + (int)(((ModProjectile)this).Projectile.ai[0] / 20f);

	private Player Owner => Main.player[((ModProjectile)this).Projectile.owner];

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 90;
		((Entity)((ModProjectile)this).Projectile).height = 90;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 225;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void AI()
	{
		Player owner = Owner;
		if (!((Entity)owner).active || owner.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		owner.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		if (IsCharging)
		{
			HandleCharge(owner);
		}
		else
		{
			HandleSwing(owner);
		}
	}

	private void HandleCharge(Player owner)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		CanHit = false;
		bool mouseHeld = Main.mouseRight;
		if (mouseHeld)
		{
			if (((ModProjectile)this).Projectile.ai[0] < 180f)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			PercentCharge = ((ModProjectile)this).Projectile.ai[0] / 180f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		float chargeRatio = ((ModProjectile)this).Projectile.ai[0] / 180f;
		if (((ModProjectile)this).Projectile.ai[0] >= 180f && !chargedSwing)
		{
			chargedSwing = true;
			if (!playedFullChargeSound)
			{
				SoundStyle item = SoundID.Item162;
				((SoundStyle)(ref item)).Volume = 0.9f;
				((SoundStyle)(ref item)).Pitch = 0.3f;
				SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				playedFullChargeSound = true;
			}
		}
		Vector2 toMouse = ((((Entity)owner).whoAmI == Main.myPlayer) ? Utils.SafeNormalize(Main.MouseWorld - ((Entity)owner).Center, Vector2.UnitX) : Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitX));
		((Entity)owner).direction = ((toMouse.X >= 0f) ? 1 : (-1));
		float windupVisual = MathHelper.Clamp(((ModProjectile)this).Projectile.ai[0] / 80f, 0f, 1f);
		float neutralAngle = ((((Entity)owner).direction == 1) ? 0f : ((float)Math.PI));
		float cockedAngle = 0f - ((float)Math.PI / 2f + (float)Math.PI * 3f / 8f * (float)((Entity)owner).direction);
		float easedWindup = 1f - (1f - windupVisual) * (1f - windupVisual) * (1f - windupVisual);
		float holdAngle = neutralAngle + MathHelper.WrapAngle(cockedAngle - neutralAngle) * easedWindup;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center + Utils.ToRotationVector2(holdAngle) * 72f;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		((ModProjectile)this).Projectile.rotation = ((((Entity)owner).direction == 1) ? (holdAngle + (float)Math.PI / 4f) : (holdAngle - (float)Math.PI / 4f - (float)Math.PI));
		owner.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - owner.MountedCenter);
		if (((Entity)owner).direction == -1)
		{
			owner.itemRotation += (float)Math.PI;
		}
		owner.itemTime = 2;
		owner.itemAnimation = 2;
		if (Utils.NextBool(Main.rand, (chargeRatio > 0.66f) ? 1 : ((chargeRatio > 0.33f) ? 2 : 3)))
		{
			float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			float radius = 28f + 36f * chargeRatio;
			int dType = (Utils.NextBool(Main.rand) ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>());
			Dust d = Dust.NewDustPerfect(((Entity)owner).Center + Utils.ToRotationVector2(angle) * radius, dType, (Vector2?)Vector2.Zero, 0, default(Color), 0.55f + chargeRatio * 0.65f);
			d.noGravity = true;
			d.velocity = Utils.ToRotationVector2(angle) * (0.8f + chargeRatio * 2.2f);
		}
		if (mouseHeld && ((Entity)owner).whoAmI == Main.myPlayer)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			int rainInterval = (int)MathHelper.Lerp(30f, 5f, chargeRatio);
			if (((ModProjectile)this).Projectile.ai[1] >= (float)rainInterval)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
				Vector2 cursorPos = Main.MouseWorld;
				float xOffset = Utils.NextFloat(Main.rand, -600f, 600f);
				Vector2 spawnPos = cursorPos + new Vector2(xOffset, -1200f);
				Vector2 aimPoint = cursorPos - new Vector2(0f, 330f);
				Vector2 toTarget = Utils.SafeNormalize(aimPoint - spawnPos, Vector2.UnitY);
				Vector2 vel = toTarget * Utils.NextFloat(Main.rand, 16f, 22f);
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, vel, ModContent.ProjectileType<AstralRipperStarfall>(), ((ModProjectile)this).Projectile.damage / 4, ((ModProjectile)this).Projectile.knockBack, ((Entity)owner).whoAmI, 0f, 0f, 0f);
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (!mouseHeld)
		{
			BeginSwing(owner);
		}
	}

	private void BeginSwing(Player owner)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.damage = (int)((float)((ModProjectile)this).Projectile.damage * (1f + PercentCharge / 2f));
		float windupVisual = MathHelper.Clamp(((ModProjectile)this).Projectile.ai[0] / 80f, 0f, 1f);
		float neutralAngle = ((((Entity)owner).direction == 1) ? 0f : ((float)Math.PI));
		float cockedAngle = 0f - ((float)Math.PI / 2f + (float)Math.PI * 3f / 8f * (float)((Entity)owner).direction);
		float easedWindup = 1f - (1f - windupVisual) * (1f - windupVisual) * (1f - windupVisual);
		float holdAngle = neutralAngle + MathHelper.WrapAngle(cockedAngle - neutralAngle) * easedWindup;
		((ModProjectile)this).Projectile.ai[2] = cockedAngle;
		((ModProjectile)this).Projectile.localAI[1] = holdAngle;
		((ModProjectile)this).Projectile.ai[1] = 0f;
		((ModProjectile)this).Projectile.localAI[0] = 1f;
		((ModProjectile)this).Projectile.netUpdate = true;
		for (int i = 0; i < 14; i++)
		{
			float a = (float)Math.PI * 2f * (float)i / 14f;
			int dType = ((i % 2 == 0) ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>());
			Dust d = Dust.NewDustPerfect(((Entity)owner).Center, dType, (Vector2?)(Utils.ToRotationVector2(a) * Utils.NextFloat(Main.rand, 4f, 8f)), 0, default(Color), 1.3f);
			d.noGravity = true;
		}
		SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	private void HandleSwing(Player owner)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		int effectiveDuration = (chargedSwing ? 16 : 25);
		((ModProjectile)this).Projectile.ai[1] += 1f;
		float progress = ((ModProjectile)this).Projectile.ai[1] / (float)effectiveDuration;
		float easedT = MathHelper.SmoothStep(0f, 1f, progress);
		float startAngle = ((ModProjectile)this).Projectile.ai[2];
		float releaseAngle = ((ModProjectile)this).Projectile.localAI[1];
		float endAngle = startAngle + 4.712389f * (float)((Entity)owner).direction;
		float curAngle;
		if (progress < 0.28f)
		{
			float windupT = MathHelper.SmoothStep(0f, 1f, progress / 0.28f);
			curAngle = releaseAngle + MathHelper.WrapAngle(startAngle - releaseAngle) * windupT;
		}
		else
		{
			float sweepT = MathHelper.SmoothStep(0f, 1f, (progress - 0.28f) / 0.72f);
			curAngle = MathHelper.Lerp(startAngle, endAngle, sweepT);
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center + Utils.ToRotationVector2(curAngle) * 72f;
		((ModProjectile)this).Projectile.rotation = ((((Entity)owner).direction == 1) ? (curAngle + (float)Math.PI / 4f) : (curAngle - (float)Math.PI / 4f - (float)Math.PI));
		owner.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - owner.MountedCenter);
		if (((Entity)owner).direction == -1)
		{
			owner.itemRotation += (float)Math.PI;
		}
		owner.itemTime = 2;
		owner.itemAnimation = 2;
		CanHit = progress >= 0.28f && progress <= 0.82f;
		if (CanHit && Utils.NextBool(Main.rand, 2))
		{
			int dType = (Utils.NextBool(Main.rand) ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>());
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, dType, (Vector2?)Utils.NextVector2Circular(Main.rand, 2f, 2f), 0, default(Color), 1.1f);
			d.noGravity = true;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, CanHit ? new Vector3(0.7f, 0.35f, 0.9f) : new Vector3(0.2f, 0.1f, 0.3f));
		if (((ModProjectile)this).Projectile.ai[1] >= (float)effectiveDuration)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		if (chargedSwing)
		{
			((HitModifiers)(ref modifiers)).SetCrit();
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 240, false);
		if (Main.netMode != 2)
		{
			SoundStyle item = SoundID.Item62;
			((SoundStyle)(ref item)).Volume = 1f + ((ModProjectile)this).Projectile.ai[0] / 180f;
			((SoundStyle)(ref item)).Pitch = -0.6f;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.numHits == 0)
		{
			RainStars(((Entity)target).Center);
		}
	}

	private void RainStars(Vector2 targetCenter)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 1)
		{
			int count = StarCount;
			for (int i = 0; i < count; i++)
			{
				float xOffset = Utils.NextFloat(Main.rand, -600f, 600f) * (float)(i + 1) / (float)count;
				Vector2 spawnPos = targetCenter + new Vector2(xOffset, -1200f);
				Vector2 aimPoint = targetCenter - new Vector2(0f, 320f);
				Vector2 toTarget = Utils.SafeNormalize(aimPoint - spawnPos, Vector2.UnitY);
				Vector2 vel = toTarget * Utils.NextFloat(Main.rand, 16f, 22f);
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, vel, ModContent.ProjectileType<AstralRipperStarfall>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Owner;
		SpriteBatch sb = Main.spriteBatch;
		Texture2D tex = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Texture2D tex2 = TextureAssets.Extra[89].Value;
		float chargeRatio = ((ModProjectile)this).Projectile.ai[0] / 180f;
		Color astralCyan = default(Color);
		((Color)(ref astralCyan))._002Ector(66, 189, 181);
		Color astralRed = default(Color);
		((Color)(ref astralRed))._002Ector(237, 93, 83);
		Color chargeColor = Color.Lerp(astralCyan, astralRed, chargeRatio);
		SpriteEffects fx = (SpriteEffects)(((Entity)owner).direction == -1);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, owner.gfxOffY);
		Vector2 origin = Utils.Size(tex) / 2f;
		float scale = 1f + (chargedSwing ? 0.12f : (chargeRatio * 0.08f));
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		if (!IsCharging)
		{
			for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
			{
				float alpha = (1f - (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.5f;
				Color trail = Color.Lerp(astralCyan, astralRed, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * alpha;
				Vector2 tPos = ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size / 2f - Main.screenPosition + new Vector2(0f, owner.gfxOffY);
				sb.Draw(tex, tPos, (Rectangle?)null, trail, ((ModProjectile)this).Projectile.oldRot[i], origin, scale * (1f - alpha * 0.4f), fx, 0f);
			}
		}
		float auraStrength = (IsCharging ? chargeRatio : Math.Max(0f, 1f - ((ModProjectile)this).Projectile.ai[1] / 25f));
		if (auraStrength > 0f)
		{
			for (int j = 0; j < 8; j++)
			{
				Vector2 offset = Utils.ToRotationVector2((float)Math.PI * 2f * (float)j / 8f + Main.GlobalTimeWrappedHourly * 4f) * (5f * auraStrength);
				Vector2 val = drawPos + offset;
				Color val2 = chargeColor;
				((Color)(ref val2)).A = 0;
				sb.Draw(tex, val, (Rectangle?)null, val2 * 0.18f * auraStrength, ((ModProjectile)this).Projectile.rotation, origin, scale, fx, 0f);
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Color drawColor = Color.Lerp(lightColor, chargeColor, chargeRatio * 0.5f);
		sb.Draw(tex, drawPos, (Rectangle?)null, drawColor, ((ModProjectile)this).Projectile.rotation, origin, scale, fx, 0f);
		if (chargedSwing)
		{
			sb.End();
			sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
			Vector2 glowOrigin = Utils.Size(tex2) / 2f;
			Vector2 playerDrawPos = ((Entity)owner).Center - Main.screenPosition + new Vector2(0f, owner.gfxOffY);
			Vector2 bladeDir = Utils.SafeNormalize(drawPos - playerDrawPos, Vector2.Zero);
			Vector2 tipPos = drawPos + bladeDir * 10f;
			tipPos.Y -= 60f;
			float pulse = (MathF.Sin(Main.GlobalTimeWrappedHourly * 8f) + 1f) / 2f;
			float twinkleScale = 0.3f + pulse * 0.4f;
			float spinAngle = Main.GlobalTimeWrappedHourly * 3f;
			sb.Draw(tex2, tipPos, (Rectangle?)null, Color.White * (0.8f + pulse * 0.6f), spinAngle, glowOrigin, twinkleScale, (SpriteEffects)0, 0f);
			sb.Draw(tex2, tipPos, (Rectangle?)null, Color.White * (0.8f + pulse * 0.6f), spinAngle + (float)Math.PI / 2f, glowOrigin, twinkleScale, (SpriteEffects)0, 0f);
			sb.Draw(tex2, tipPos, (Rectangle?)null, astralRed * (0.75f + pulse * 0.75f), spinAngle + (float)Math.PI / 4f, glowOrigin, twinkleScale * 0.6f, (SpriteEffects)0, 0f);
			sb.Draw(tex2, tipPos, (Rectangle?)null, astralCyan * (0.75f + pulse * 0.75f), spinAngle - (float)Math.PI / 4f, glowOrigin, twinkleScale * 0.6f, (SpriteEffects)0, 0f);
			sb.End();
			sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		}
		return false;
	}
}
