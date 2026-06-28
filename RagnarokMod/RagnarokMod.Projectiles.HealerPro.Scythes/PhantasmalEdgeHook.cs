using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using ReLogic.Content;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class PhantasmalEdgeHook : ModProjectile, ILocalizedModType, IModType
{
	private enum AIState
	{
		PreLaunch,
		Launching,
		MissedRetract,
		EnemyHitRetract,
		BossHitRetract
	}

	private const string ChainAssetPath = "RagnarokMod/Projectiles/HealerPro/Scythes/PhantasmalEdgeChain";

	private static Asset<Texture2D> chain;

	private bool enemyhit = false;

	private bool bosshit = false;

	private NPC hitTarget;

	private bool kaboom = false;

	private SlotId soundSlot;

	public Player player => Main.player[((ModProjectile)this).Projectile.owner];

	private AIState CurrentAIState
	{
		get
		{
			return (AIState)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (float)value;
		}
	}

	public ref float StateTimer => ref ((ModProjectile)this).Projectile.ai[1];

	public override void Load()
	{
		chain = ModContent.Request<Texture2D>("RagnarokMod/Projectiles/HealerPro/Scythes/PhantasmalEdgeChain", (AssetRequestMode)2);
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 12;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.timeLeft = 3600;
		((ModProjectile)this).Projectile.penetrate = -1;
		((Entity)((ModProjectile)this).Projectile).width = 152;
		((Entity)((ModProjectile)this).Projectile).height = 148;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
		((ModProjectile)this).Projectile.soundDelay = 0;
	}

	public override void AI()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)player).active || player.dead || player.noItems || player.CCed || Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)player).Center) > 3500f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((Entity)player).direction != -1)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).DirectionFrom(((Entity)player).Center)) + MathHelper.ToRadians(45f);
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)player).Center)) - MathHelper.ToRadians(45f);
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && Main.mapFullscreen)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 1f, 0.686f, 0.686f);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 5;
		player.itemAnimation = 5;
		Vector2 mCenter = player.MountedCenter;
		float maxDist = 3000f;
		float launchSpeed = 25f;
		float missedPullSpeed = 20f;
		float enemyPullSpeed = 10f;
		float bossPullSpeed = 15f;
		float pullingAcceleration = 5f;
		float healerAtkSpd = player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		missedPullSpeed *= healerAtkSpd;
		enemyPullSpeed *= healerAtkSpd;
		bossPullSpeed *= healerAtkSpd;
		launchSpeed *= healerAtkSpd;
		pullingAcceleration *= healerAtkSpd;
		switch (CurrentAIState)
		{
		case AIState.PreLaunch:
		{
			Vector2 uVTM = Utils.SafeNormalize(Utils.DirectionTo(mCenter, Main.MouseWorld), Vector2.UnitX * (float)((Entity)player).direction);
			((Entity)((ModProjectile)this).Projectile).velocity = uVTM * launchSpeed + ((Entity)player).velocity;
			CurrentAIState = AIState.Launching;
			StateTimer = 0f;
			((ModProjectile)this).Projectile.netUpdate = true;
			break;
		}
		case AIState.Launching:
			if (((ModProjectile)this).Projectile.soundDelay == 0)
			{
				soundSlot = SoundEngine.PlaySound(ref RagnarokModSounds.HookLaunch, (Vector2?)null, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.soundDelay = 120;
			}
			if ((((Entity)((ModProjectile)this).Projectile).Distance(mCenter) >= maxDist && !enemyhit && !bosshit) || !CalamityUtils.Calamity(player).mouseRight)
			{
				ActiveSound sound = default(ActiveSound);
				SoundEngine.TryGetActiveSound(soundSlot, ref sound);
				if (sound != null)
				{
					sound.Stop();
				}
				((ModProjectile)this).Projectile.soundDelay = 0;
				CurrentAIState = AIState.MissedRetract;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			else if (enemyhit)
			{
				ActiveSound sound2 = default(ActiveSound);
				SoundEngine.TryGetActiveSound(soundSlot, ref sound2);
				if (sound2 != null)
				{
					sound2.Stop();
				}
				((ModProjectile)this).Projectile.soundDelay = 0;
				CurrentAIState = AIState.EnemyHitRetract;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			else if (bosshit)
			{
				ActiveSound sound3 = default(ActiveSound);
				SoundEngine.TryGetActiveSound(soundSlot, ref sound3);
				if (sound3 != null)
				{
					sound3.Stop();
				}
				((ModProjectile)this).Projectile.soundDelay = 0;
				CurrentAIState = AIState.BossHitRetract;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			else
			{
				player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
				StateTimer += 1f;
			}
			break;
		case AIState.MissedRetract:
		{
			if (((ModProjectile)this).Projectile.soundDelay == 0)
			{
				soundSlot = SoundEngine.PlaySound(ref RagnarokModSounds.HookRetract, (Vector2?)null, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.soundDelay = 420;
			}
			Vector2 uVTP2 = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).DirectionTo(mCenter), Vector2.Zero);
			if (((Entity)((ModProjectile)this).Projectile).Distance(mCenter) <= missedPullSpeed)
			{
				((ModProjectile)this).Projectile.Kill();
				break;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.MoveTowards(((Entity)((ModProjectile)this).Projectile).velocity, uVTP2 * missedPullSpeed, pullingAcceleration);
			player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			break;
		}
		case AIState.EnemyHitRetract:
		{
			if (((ModProjectile)this).Projectile.soundDelay == 0)
			{
				soundSlot = SoundEngine.PlaySound(ref RagnarokModSounds.HookRetract, (Vector2?)null, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.soundDelay = 420;
			}
			kaboom = true;
			Vector2 uVTP3 = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).DirectionTo(mCenter), Vector2.Zero);
			if (((Entity)((ModProjectile)this).Projectile).Distance(mCenter) <= (float)(3 * ((Entity)hitTarget).width))
			{
				((ModProjectile)this).Projectile.Kill();
				break;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.MoveTowards(((Entity)((ModProjectile)this).Projectile).velocity, uVTP3 * enemyPullSpeed, pullingAcceleration);
			((Entity)hitTarget).Center = ((Entity)((ModProjectile)this).Projectile).Center;
			player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			break;
		}
		case AIState.BossHitRetract:
		{
			player.GetRagnarokModPlayer().oneTimeDamageReduction = 0.975f;
			if (((ModProjectile)this).Projectile.soundDelay == 0)
			{
				soundSlot = SoundEngine.PlaySound(ref RagnarokModSounds.HookRetract, (Vector2?)null, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.soundDelay = 420;
			}
			kaboom = true;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)hitTarget).Center;
			Vector2 uVTP = Utils.SafeNormalize(((Entity)player).DirectionTo(((Entity)((ModProjectile)this).Projectile).Center), Vector2.Zero);
			if (((Entity)((ModProjectile)this).Projectile).Distance(mCenter) <= (float)(4 * ((Entity)hitTarget).width) || (StateTimer > 30f && ((Entity)player).velocity == Vector2.Zero) || (double)((ModProjectile)this).Projectile.scale < 0.05)
			{
				player.GetRagnarokModPlayer().oneTimeDamageReduction = 0f;
				if (StateTimer > 30f)
				{
					player.immune = true;
					player.immuneNoBlink = true;
					player.immuneTime = 80;
				}
				((ModProjectile)this).Projectile.Kill();
			}
			else
			{
				((Entity)player).velocity = Utils.MoveTowards(((Entity)player).velocity, uVTP * bossPullSpeed, pullingAcceleration);
				player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.scale *= 0.99f;
				StateTimer += 1f;
			}
			break;
		}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (hitTarget == null)
		{
			if (target.boss)
			{
				bosshit = true;
				hitTarget = target;
			}
			else
			{
				enemyhit = true;
				hitTarget = target;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		ActiveSound sound = default(ActiveSound);
		SoundEngine.TryGetActiveSound(soundSlot, ref sound);
		if (sound != null)
		{
			sound.Stop();
		}
		if (kaboom)
		{
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
			((ModProjectile)this).Projectile.Damage();
			for (int i = 0; i < 3; i++)
			{
				int firespeck = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 100, default(Color), 1.5f);
				Main.dust[firespeck].position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedByRandom(Vector2.UnitY, 3.1415927410125732) * (float)Main.rand.NextDouble() * (float)((Entity)((ModProjectile)this).Projectile).width / 2f;
			}
			for (int j = 0; j < 10; j++)
			{
				int morefirespec = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 0, default(Color), 2.5f);
				Main.dust[morefirespec].position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedByRandom(Vector2.UnitY, 3.1415927410125732) * (float)Main.rand.NextDouble() * (float)((Entity)((ModProjectile)this).Projectile).width / 2f;
				Main.dust[morefirespec].noGravity = true;
				Dust dust = Main.dust[morefirespec];
				dust.velocity *= 2f;
			}
			for (int k = 0; k < 5; k++)
			{
				int finalfirefleck = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[finalfirefleck].position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Utils.RotatedByRandom(Vector2.UnitX, 3.1415927410125732), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) * (float)((Entity)((ModProjectile)this).Projectile).width / 2f;
				Main.dust[finalfirefleck].noGravity = true;
				Dust dust2 = Main.dust[finalfirefleck];
				dust2.velocity *= 2f;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		ChainHandler(ref lightColor);
		lightColor = Color.White;
		return true;
	}

	public void ChainHandler(ref Color lightColor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 playerArmPosition = Main.GetPlayerArmPosition(((ModProjectile)this).Projectile);
		playerArmPosition.Y -= Main.player[((ModProjectile)this).Projectile.owner].gfxOffY;
		Rectangle? chainSourceRectangle = null;
		float chainHeightAdjustment = 0f;
		Vector2 chainOrigin = (chainSourceRectangle.HasValue ? (Utils.Size(chainSourceRectangle.Value) / 2f) : (Utils.Size(chain) / 2f));
		Vector2 chainDrawPosition = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 vectorFromProjectileToPlayerArms = Utils.MoveTowards(playerArmPosition, chainDrawPosition, 4f) - chainDrawPosition;
		Vector2 unitVectorFromProjectileToPlayerArms = Utils.SafeNormalize(vectorFromProjectileToPlayerArms, Vector2.Zero);
		float chainSegmentLength = (float)(chainSourceRectangle.HasValue ? chainSourceRectangle.Value.Height : Utils.Height(chain)) + chainHeightAdjustment;
		if (chainSegmentLength == 0f)
		{
			chainSegmentLength = 10f;
		}
		float chainRotation = Utils.ToRotation(unitVectorFromProjectileToPlayerArms) + (float)Math.PI / 2f;
		int chainCount = 0;
		for (float chainLengthRemainingToDraw = ((Vector2)(ref vectorFromProjectileToPlayerArms)).Length() + chainSegmentLength / 2f; chainLengthRemainingToDraw > 0f; chainLengthRemainingToDraw -= chainSegmentLength)
		{
			Main.spriteBatch.Draw(chain.Value, chainDrawPosition - Main.screenPosition, chainSourceRectangle, Color.LightPink, chainRotation, chainOrigin, 1f, (SpriteEffects)0, 0f);
			chainDrawPosition += unitVectorFromProjectileToPlayerArms * chainSegmentLength;
			chainCount++;
		}
		if (CurrentAIState == AIState.Launching)
		{
			Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
			Vector2 drawOrigin = ((Entity)((ModProjectile)this).Projectile).Size / 2f;
			for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				Vector2 pos = ((ModProjectile)this).Projectile.oldPos[k] + drawOrigin;
				Color drawColor = Color.White * (1f / ((float)k + 1f));
				SpriteEffects flipped = ((((Entity)((ModProjectile)this).Projectile).oldDirection != 1) ? ((SpriteEffects)1) : ((SpriteEffects)0));
				Main.EntitySpriteDraw(texture, pos - Main.screenPosition, (Rectangle?)null, drawColor, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, flipped, 0f);
			}
		}
	}
}
