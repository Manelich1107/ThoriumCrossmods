using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public abstract class FlailProBase : ThoriumProjectile
{
	/// <summary>
	/// Defines the stats of the flail. Additional AI behavior is not handled through this
	/// </summary>
	/// <param name="LaunchTimeLimit">How much time the projectile can go before retracting (LaunchSpeed and LaunchTimeLimit will set the flail's range (multiply together))</param>
	/// <param name="LaunchSpeed">How fast the projectile can move</param>
	/// <param name="MaxRetractSpeed">The max speed the projectile will have while retracting</param>
	/// <param name="MaxForcedRetractSpeed">The max speed the projectile will have while being forced to retract. Usually 4 to 5 higher than <paramref name="MaxRetractSpeed" /></param>
	/// <param name="MaxLaunchLength">How far the projectile's chain can stretch before being forced to retract when in launched state. Vanilla flails dont change this</param>
	/// <param name="RetractAccel">How quickly the projectile will accelerate back towards the player while retracting. Vanilla flails dont change this</param>
	/// <param name="ForcedRetractAccel">How quickly the projectile will accelerate back towards the player while being forced to retract. Vanilla flails dont change this</param>
	/// <param name="UnusedRetractAccel">Unused</param>
	/// <param name="UnusedMaxRetractSpeed">Unused</param>
	/// <param name="UnusedChainLength">Unused</param>
	/// <param name="DefaultHitCooldown">How often the flail hits when resting on the ground, or retracting. Vanilla flails dont change this</param>
	/// <param name="SpinHitCooldown">How often the flail hits when spinning. Vanilla lategame flails have this 25% lower</param>
	/// <param name="MovingHitCooldown">How often the flail hits when moving. Vanilla flails dont change this</param>
	/// <param name="SpinSpeed">How fast the flail spins during spinning. Set to half of <paramref name="SpinHitCooldown" /> usually</param>
	/// <param name="SpinDistance">How far away the flail spins during spinning</param>
	/// <param name="SpinHitRadius">How far away the flail should damage enemies during spinning</param>
	/// <param name="ForwardFacing">If the flail has a tip/face, will rotate accordingly. Sprite needs to point downwards</param>
	public record struct FlailStats(int LaunchTimeLimit, float LaunchSpeed, float MaxRetractSpeed, float MaxForcedRetractSpeed, float MaxLaunchLength = 800f, float RetractAccel = 3f, float ForcedRetractAccel = 6f, float UnusedRetractAccel = 1f, float UnusedMaxRetractSpeed = 14f, int UnusedChainLength = 60, int DefaultHitCooldown = 10, int SpinHitCooldown = 20, int MovingHitCooldown = 10, float SpinSpeed = 10f, float SpinDistance = 30f, float SpinHitRadius = 55f, bool ForwardFacing = false);

	public enum AIState
	{
		Spinning,
		LaunchingForward,
		Retracting,
		UnusedState,
		ForcedRetracting,
		Ricochet,
		Dropping
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_Shimmer _003C0_003E__On_Projectile_Shimmer;
	}

	private static Dictionary<int, FlailStats> _flailStatsDefaults;

	private static bool loadedOnce;

	public AIState State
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

	public ref float CollisionCounter => ref ((ModProjectile)this).Projectile.localAI[0];

	public ref float SpinningStateTimer => ref ((ModProjectile)this).Projectile.localAI[1];

	private static Dictionary<int, FlailStats> FlailStatsDefaults
	{
		get
		{
			if (_flailStatsDefaults == null)
			{
				_flailStatsDefaults = new Dictionary<int, FlailStats>();
			}
			return _flailStatsDefaults;
		}
	}

	public virtual string ChainTexturePath => ((ModProjectile)this).Texture + "_Chain";

	public override void Load()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (!loadedOnce)
		{
			loadedOnce = true;
			object obj = _003C_003EO._003C0_003E__On_Projectile_Shimmer;
			if (obj == null)
			{
				hook_Shimmer val = On_Projectile_Shimmer;
				_003C_003EO._003C0_003E__On_Projectile_Shimmer = val;
				obj = (object)val;
			}
			On_Projectile.Shimmer += (hook_Shimmer)obj;
		}
	}

	private static void On_Projectile_Shimmer(orig_Shimmer orig, Projectile self)
	{
		if (self.ModProjectile is FlailProBase flail)
		{
			if (flail.State != AIState.Retracting && flail.State != AIState.ForcedRetracting)
			{
				if (((Entity)self).velocity.Y > 0f)
				{
					((Entity)self).velocity.Y *= -1f;
					self.netUpdate = true;
				}
				((Entity)self).velocity.Y -= 0.4f;
				if (((Entity)self).velocity.Y < -8f)
				{
					((Entity)self).velocity.Y = -8f;
				}
			}
		}
		else
		{
			ModProjectile modProjectile = self.ModProjectile;
			if ((object)((modProjectile != null) ? ((ModType)modProjectile).Mod : null) == ThoriumMod.mod && ThoriumCacheHandler.FlailProjectileIDCache.Contains(self.type))
			{
				self.Kill();
			}
		}
		orig.Invoke(self);
	}

	public override void Unload()
	{
		_flailStatsDefaults = null;
		loadedOnce = false;
	}

	public sealed override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
		ThoriumCacheHandler.FlailProjectileIDCache.Add(((ModProjectile)this).Projectile.type);
		SafeSetStaticDefaults();
	}

	/// <summary>
	/// Use this instead of SetStaticDefaults
	/// </summary>
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		SafeSetDefaults();
	}

	/// <summary>
	/// Use this instead of SetDefaults
	/// </summary>
	public virtual void SafeSetDefaults()
	{
	}

	/// <summary>
	/// How to:
	/// Tile range: Round(LaunchTimeLimit * LaunchSpeed + projectile_width * 0.5 * projectile_scale) / 16 + 1)<br />
	/// <br />
	/// Test values ingame without having to reload:<br />
	/// In addition to this, also add ModifyFlailStats hook, and edit it, like "flailStats.LaunchTimeLimit = 123"<br />
	/// When you are done, copy the stats into this method and delete the other hook<br />
	/// </summary>
	public void SetFlailStats(FlailStats flailStats)
	{
		FlailStatsDefaults[((ModProjectile)this).Projectile.type] = flailStats;
	}

	public bool TryGetFlailStats(out FlailStats flailStats)
	{
		FlailStatsDefaults.TryGetValue(((ModProjectile)this).Projectile.type, out flailStats);
		bool num = flailStats != default(FlailStats);
		if (num)
		{
			ModifyFlailStats(ref flailStats);
		}
		return num;
	}

	/// <summary>
	/// Allows you to dynamically change the data based on the default given through this projectiles stats
	/// </summary>
	public virtual void ModifyFlailStats(ref FlailStats flailStats)
	{
	}

	/// <summary>
	/// Called after all regular AI has ran. Use it to spawn dust
	/// </summary>
	public virtual void SafeAI(Player player, bool doFastThrowDust)
	{
	}

	/// <summary>
	/// Called from <see cref="F:ThoriumMod.Projectiles.FlailProBase.AIState.Spinning" />, before the state changes.
	/// <br />Clientside
	/// </summary>
	public virtual void OnLaunchingForward()
	{
	}

	/// <summary>
	/// Called from <see cref="F:ThoriumMod.Projectiles.FlailProBase.AIState.LaunchingForward" />, before the state changes
	/// </summary>
	public virtual void OnRetracting()
	{
	}

	/// <summary>
	/// Called from <see cref="F:ThoriumMod.Projectiles.FlailProBase.AIState.LaunchingForward" />, <see cref="F:ThoriumMod.Projectiles.FlailProBase.AIState.Retracting" />, and <see cref="F:ThoriumMod.Projectiles.FlailProBase.AIState.Ricochet" />, before the state changes
	/// </summary>
	public virtual void OnDropping()
	{
	}

	public sealed override void AI()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!((Entity)player).active || player.dead || player.noItems || player.CCed || ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 810000f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && Main.mapFullscreen)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (!TryGetFlailStats(out var flailStats))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Vector2 mountedCenter = player.MountedCenter;
		bool doFastThrowDust = false;
		bool shouldOwnerHitCheck = false;
		int launchTimeLimit = flailStats.LaunchTimeLimit;
		float launchSpeed = flailStats.LaunchSpeed;
		float maxLaunchLength = flailStats.MaxLaunchLength;
		float retractAccel = flailStats.RetractAccel;
		float maxRetractSpeed = flailStats.MaxRetractSpeed;
		float forcedRetractAccel = flailStats.ForcedRetractAccel;
		float maxForcedRetractSpeed = flailStats.MaxForcedRetractSpeed;
		float unusedRetractAccel = flailStats.UnusedRetractAccel;
		float unusedMaxRetractSpeed = flailStats.UnusedMaxRetractSpeed;
		int unusedChainLength = flailStats.UnusedChainLength;
		int defaultHitCooldown = flailStats.DefaultHitCooldown;
		int spinHitCooldown = flailStats.SpinHitCooldown;
		int movingHitCooldown = flailStats.MovingHitCooldown;
		float spinSpeed = flailStats.SpinSpeed;
		float spinDistance = flailStats.SpinDistance;
		int ricochetTimeLimit = launchTimeLimit + 5;
		float meleeSpeedMultiplier = player.GetTotalAttackSpeed(DamageClass.Melee);
		launchSpeed *= meleeSpeedMultiplier;
		unusedRetractAccel *= meleeSpeedMultiplier;
		unusedMaxRetractSpeed *= meleeSpeedMultiplier;
		retractAccel *= meleeSpeedMultiplier;
		maxRetractSpeed *= meleeSpeedMultiplier;
		forcedRetractAccel *= meleeSpeedMultiplier;
		maxForcedRetractSpeed *= meleeSpeedMultiplier;
		float launchRange = launchSpeed * (float)launchTimeLimit;
		float maxDroppedRange = launchRange + 160f;
		((ModProjectile)this).Projectile.localNPCHitCooldown = defaultHitCooldown;
		Vector2 unitVectorTowardsPlayer = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).DirectionTo(mountedCenter), Vector2.Zero);
		switch (State)
		{
		case AIState.Spinning:
		{
			shouldOwnerHitCheck = true;
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Vector2 unitVectorTowardsMouse = Utils.SafeNormalize(Utils.DirectionTo(mountedCenter, Main.MouseWorld), Vector2.UnitX * (float)((Entity)player).direction);
				player.ChangeDir(Utils.ToDirectionInt(unitVectorTowardsMouse.X > 0f));
				if (!player.channel)
				{
					OnLaunchingForward();
					State = AIState.LaunchingForward;
					StateTimer = 0f;
					((Entity)((ModProjectile)this).Projectile).velocity = unitVectorTowardsMouse * launchSpeed + ((Entity)player).velocity;
					((Entity)((ModProjectile)this).Projectile).Center = mountedCenter;
					((ModProjectile)this).Projectile.netUpdate = true;
					((ModProjectile)this).Projectile.ResetLocalNPCHitImmunity();
					((ModProjectile)this).Projectile.localNPCHitCooldown = movingHitCooldown;
					break;
				}
			}
			SpinningStateTimer += 1f;
			Vector2 offsetFromPlayer = Utils.RotatedBy(new Vector2((float)((Entity)player).direction), (double)((float)Math.PI * spinSpeed * (SpinningStateTimer / 60f) * (float)((Entity)player).direction), default(Vector2));
			offsetFromPlayer.Y *= 0.8f;
			if (offsetFromPlayer.Y * player.gravDir > 0f)
			{
				offsetFromPlayer.Y *= 0.5f;
			}
			((Entity)((ModProjectile)this).Projectile).Center = mountedCenter + offsetFromPlayer * spinDistance + new Vector2(0f, player.gfxOffY);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.localNPCHitCooldown = spinHitCooldown;
			break;
		}
		case AIState.LaunchingForward:
		{
			doFastThrowDust = true;
			bool shouldSwitchToRetracting = StateTimer++ >= (float)launchTimeLimit;
			shouldSwitchToRetracting |= ((Entity)((ModProjectile)this).Projectile).DistanceSQ(mountedCenter) >= maxLaunchLength * maxLaunchLength;
			if (player.controlUseItem)
			{
				OnDropping();
				State = AIState.Dropping;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
				Projectile projectile6 = ((ModProjectile)this).Projectile;
				((Entity)projectile6).velocity = ((Entity)projectile6).velocity * 0.2f;
				break;
			}
			if (shouldSwitchToRetracting)
			{
				OnRetracting();
				State = AIState.Retracting;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
				Projectile projectile7 = ((ModProjectile)this).Projectile;
				((Entity)projectile7).velocity = ((Entity)projectile7).velocity * 0.3f;
			}
			player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			((ModProjectile)this).Projectile.localNPCHitCooldown = movingHitCooldown;
			break;
		}
		case AIState.Retracting:
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(mountedCenter) <= maxRetractSpeed * maxRetractSpeed)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			if (player.controlUseItem)
			{
				OnDropping();
				State = AIState.Dropping;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.2f;
			}
			else
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.98f;
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.MoveTowards(((Entity)((ModProjectile)this).Projectile).velocity, unitVectorTowardsPlayer * maxRetractSpeed, retractAccel);
				player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			}
			break;
		case AIState.UnusedState:
		{
			if (!player.controlUseItem)
			{
				State = AIState.ForcedRetracting;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
				break;
			}
			float currentChainLength = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(mountedCenter);
			((ModProjectile)this).Projectile.tileCollide = StateTimer == 1f;
			bool flag3 = currentChainLength <= launchRange * launchRange;
			if (flag3 != ((ModProjectile)this).Projectile.tileCollide)
			{
				((ModProjectile)this).Projectile.tileCollide = flag3;
				StateTimer = (((ModProjectile)this).Projectile.tileCollide ? 1 : 0);
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			if (currentChainLength > (float)(unusedChainLength * unusedChainLength))
			{
				if (currentChainLength >= launchRange * launchRange)
				{
					Projectile projectile4 = ((ModProjectile)this).Projectile;
					((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.5f;
					((Entity)((ModProjectile)this).Projectile).velocity = Utils.MoveTowards(((Entity)((ModProjectile)this).Projectile).velocity, Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).DirectionTo(mountedCenter), Vector2.Zero) * unusedMaxRetractSpeed, unusedMaxRetractSpeed);
				}
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				((Entity)projectile5).velocity = ((Entity)projectile5).velocity * 0.98f;
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.MoveTowards(((Entity)((ModProjectile)this).Projectile).velocity, Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).DirectionTo(mountedCenter), Vector2.Zero) * unusedMaxRetractSpeed, unusedRetractAccel);
			}
			else
			{
				if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).LengthSquared() < 36f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.96f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.2f;
				}
				if (((Entity)player).velocity.X == 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.96f;
				}
			}
			player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			break;
		}
		case AIState.ForcedRetracting:
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(mountedCenter) <= maxForcedRetractSpeed * maxForcedRetractSpeed)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.MoveTowards(((Entity)((ModProjectile)this).Projectile).velocity, unitVectorTowardsPlayer * maxForcedRetractSpeed, forcedRetractAccel);
			Vector2 target = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity;
			Vector2 value = Utils.SafeNormalize(Utils.DirectionFrom(mountedCenter, target), Vector2.Zero);
			if (Vector2.Dot(unitVectorTowardsPlayer, value) < 0f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			break;
		}
		case AIState.Ricochet:
			if (StateTimer++ >= (float)ricochetTimeLimit)
			{
				OnDropping();
				State = AIState.Dropping;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			else
			{
				((ModProjectile)this).Projectile.localNPCHitCooldown = movingHitCooldown;
				((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.6f;
				((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.95f;
				player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			}
			break;
		case AIState.Dropping:
			if (!player.controlUseItem || ((Entity)((ModProjectile)this).Projectile).DistanceSQ(mountedCenter) > maxDroppedRange * maxDroppedRange)
			{
				State = AIState.ForcedRetracting;
				StateTimer = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
				break;
			}
			if (!((Entity)((ModProjectile)this).Projectile).shimmerWet)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.8f;
			}
			((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.95f;
			player.ChangeDir(Utils.ToDirectionInt(((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X));
			break;
		}
		((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		((ModProjectile)this).Projectile.ownerHitCheck = shouldOwnerHitCheck;
		if (flailStats.ForwardFacing)
		{
			if (State == AIState.Ricochet || State == AIState.Dropping)
			{
				if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).LengthSquared() > 1f)
				{
					((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
				}
				else
				{
					Projectile projectile8 = ((ModProjectile)this).Projectile;
					projectile8.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
				}
			}
			else
			{
				Vector2 vectorTowardsPlayer = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).DirectionTo(mountedCenter), Vector2.Zero);
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(vectorTowardsPlayer) + (float)Math.PI / 2f;
			}
		}
		else if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).LengthSquared() > 1f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
		}
		else
		{
			Projectile projectile9 = ((ModProjectile)this).Projectile;
			projectile9.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.SetDummyItemTime(2);
		player.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).DirectionFrom(mountedCenter));
		if (((Entity)((ModProjectile)this).Projectile).Center.X < mountedCenter.X)
		{
			player.itemRotation += (float)Math.PI;
		}
		player.itemRotation = MathHelper.WrapAngle(player.itemRotation);
		SafeAI(player, doFastThrowDust);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetFlailStats(out var flailStats))
		{
			return false;
		}
		int defaultHitCooldown = flailStats.DefaultHitCooldown;
		int impactIntensity = 0;
		Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
		float bounceFactor = 0.2f;
		if (State == AIState.LaunchingForward || State == AIState.Ricochet)
		{
			bounceFactor = 0.4f;
		}
		if (State == AIState.Dropping)
		{
			bounceFactor = 0f;
		}
		if (oldVelocity.X != ((Entity)((ModProjectile)this).Projectile).velocity.X)
		{
			if (Math.Abs(oldVelocity.X) > 4f)
			{
				impactIntensity = 1;
			}
			((Entity)((ModProjectile)this).Projectile).velocity.X = (0f - oldVelocity.X) * bounceFactor;
			CollisionCounter += 1f;
		}
		if (oldVelocity.Y != ((Entity)((ModProjectile)this).Projectile).velocity.Y)
		{
			if (Math.Abs(oldVelocity.Y) > 4f)
			{
				impactIntensity = 1;
			}
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (0f - oldVelocity.Y) * bounceFactor;
			CollisionCounter += 1f;
		}
		if (State == AIState.LaunchingForward)
		{
			State = AIState.Ricochet;
			((ModProjectile)this).Projectile.localNPCHitCooldown = defaultHitCooldown;
			((ModProjectile)this).Projectile.netUpdate = true;
			Point scanAreaStart = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).TopLeft);
			Point scanAreaEnd = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).BottomRight);
			impactIntensity = 2;
			bool causedShockwaves = default(bool);
			((ModProjectile)this).Projectile.CreateImpactExplosion(2, ((Entity)((ModProjectile)this).Projectile).Center, ref scanAreaStart, ref scanAreaEnd, ((Entity)((ModProjectile)this).Projectile).width, ref causedShockwaves);
			((ModProjectile)this).Projectile.CreateImpactExplosion2_FlailTileCollision(((Entity)((ModProjectile)this).Projectile).Center, causedShockwaves, velocity);
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).position = ((Entity)projectile).position - velocity;
		}
		if (impactIntensity > 0)
		{
			((ModProjectile)this).Projectile.netUpdate = true;
			for (int i = 0; i < impactIntensity; i++)
			{
				Collision.HitTiles(((Entity)((ModProjectile)this).Projectile).position, velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height);
			}
			SoundEngine.PlaySound(ref SoundID.Dig, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		if (State != AIState.UnusedState && State != AIState.Spinning && State != AIState.Ricochet && State != AIState.Dropping && CollisionCounter >= 10f)
		{
			State = AIState.ForcedRetracting;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		return false;
	}

	public override bool? CanDamage()
	{
		if (State == AIState.Spinning && SpinningStateTimer <= 12f)
		{
			return false;
		}
		return ((ModProjectile)this).CanDamage();
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (State == AIState.Spinning)
		{
			if (!TryGetFlailStats(out var flailStats))
			{
				return false;
			}
			Vector2 mountedCenter = Main.player[((ModProjectile)this).Projectile.owner].MountedCenter;
			Vector2 shortestVectorFromPlayerToTarget = Utils.ClosestPointInRect(targetHitbox, mountedCenter) - mountedCenter;
			shortestVectorFromPlayerToTarget.Y /= 0.8f;
			float hitRadius = flailStats.SpinHitRadius;
			return ((Vector2)(ref shortestVectorFromPlayerToTarget)).LengthSquared() <= hitRadius * hitRadius;
		}
		return ((ModProjectile)this).Colliding(projHitbox, targetHitbox);
	}

	public sealed override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (State == AIState.Spinning)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 1.2f;
		}
		else if (State == AIState.LaunchingForward || State == AIState.Retracting)
		{
			ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
			sourceDamage2 *= 2f;
		}
		((HitModifiers)(ref modifiers)).HitDirectionOverride = Utils.ToDirectionInt(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X < ((Entity)target).Center.X);
		if (State == AIState.Spinning)
		{
			ref StatModifier knockback = ref modifiers.Knockback;
			knockback *= 0.25f;
		}
		else if (State == AIState.Dropping)
		{
			ref StatModifier knockback2 = ref modifiers.Knockback;
			knockback2 *= 0.5f;
		}
		SafeModifyHitNPC(target, ref modifiers);
	}

	/// <summary>
	/// Use this instead of ModifyHitNPC
	/// </summary>
	public virtual void SafeModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
	}

	public virtual bool ModifyChainDraw(ref Asset<Texture2D> texture, ref Vector2 playerArmPosition, ref Rectangle? chainSourceRectangle, ref float segmentLengthOffset)
	{
		return true;
	}

	public virtual bool PreChainDraw(int segment, ref Asset<Texture2D> chainTexture, ref Vector2 chainPosition, ref Rectangle? chainSourceRectangle, ref Color chainDrawColor, ref float chainRotation, ref Vector2 chainOrigin)
	{
		return true;
	}

	public override bool PreDrawExtras()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 playerArmPosition = Main.GetPlayerArmPosition(((ModProjectile)this).Projectile);
		playerArmPosition.Y -= player.gfxOffY;
		playerArmPosition.Y += player.gravDir * -2f;
		Asset<Texture2D> chainTexture = ModContent.Request<Texture2D>(ChainTexturePath, (AssetRequestMode)2);
		float chainHeightAdjustment = 0f;
		Rectangle? chainSourceRectangle = null;
		if (!ModifyChainDraw(ref chainTexture, ref playerArmPosition, ref chainSourceRectangle, ref chainHeightAdjustment))
		{
			return false;
		}
		Vector2 chainOrigin = (chainSourceRectangle.HasValue ? (Utils.Size(chainSourceRectangle.Value) / 2f) : (Utils.Size(chainTexture) / 2f));
		Vector2 chainPosition = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 vectorFromProjectileToPlayerArms = Utils.MoveTowards(playerArmPosition, chainPosition, 4f) - chainPosition;
		Vector2 unitVectorFromProjectileToPlayerArms = Utils.SafeNormalize(vectorFromProjectileToPlayerArms, Vector2.Zero);
		float chainSegmentLength = (float)(chainSourceRectangle.HasValue ? chainSourceRectangle.Value.Height : Utils.Height(chainTexture)) + chainHeightAdjustment;
		if (chainSegmentLength == 0f)
		{
			chainSegmentLength = 10f;
		}
		float chainRotation = Utils.ToRotation(unitVectorFromProjectileToPlayerArms) + (float)Math.PI / 2f;
		int chainCount = 0;
		for (float chainLengthRemaining = ((Vector2)(ref vectorFromProjectileToPlayerArms)).Length() + chainSegmentLength / 2f; chainLengthRemaining > 0f; chainLengthRemaining -= chainSegmentLength)
		{
			Color chainDrawColor = Lighting.GetColor((int)chainPosition.X / 16, (int)(chainPosition.Y / 16f));
			Asset<Texture2D> chainTextureToDraw = chainTexture;
			if (PreChainDraw(chainCount, ref chainTextureToDraw, ref chainPosition, ref chainSourceRectangle, ref chainDrawColor, ref chainRotation, ref chainOrigin))
			{
				Main.EntitySpriteDraw(chainTextureToDraw.Value, chainPosition - Main.screenPosition, chainSourceRectangle, chainDrawColor, chainRotation, chainOrigin, 1f, (SpriteEffects)0, 0f);
			}
			chainPosition += unitVectorFromProjectileToPlayerArms * chainSegmentLength;
			chainCount++;
		}
		return true;
	}

	public sealed override bool PreDraw(ref Color lightColor)
	{
		if (!SafePreDraw(ref lightColor))
		{
			return false;
		}
		return true;
	}

	public virtual bool SafePreDraw(ref Color lightColor)
	{
		return true;
	}
}
