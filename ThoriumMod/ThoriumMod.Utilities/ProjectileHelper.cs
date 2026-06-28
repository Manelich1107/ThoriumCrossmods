using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.NPCs;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Utilities;

internal static class ProjectileHelper
{
	internal delegate void CustomHealing(Player player, Player target, ref int heals, ref int selfHeals);

	/// <summary>
	/// Performs healing on a player. Handles projectile.penetrate on heal and returns true if penetrate reaches 0. This method should not be used outside of this class
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="target">The player that's getting healed</param>
	/// <param name="healAmount">The flat amount healed</param>
	/// <param name="onHealEffects">If this heal should do "on heal" effects. true by default</param>
	/// <param name="bonusHealing">If bonus heal should be added to healAmount. true by default</param>
	/// <param name="self">If true, means the healer is healing itself. false by default</param>
	/// <param name="ignoreSetTarget">If true, doesn't set healed target. Useful if self-healing. false by default</param>
	/// <param name="statistics">If false, doesn't register various statistics for the heal</param>
	/// <param name="customHealing">A method executed on heal, allows you to change heal amount dynamically. Called before adding bonus heal. null by default</param>
	private static bool ThoriumHealTarget(this Projectile projectile, Player target, int healAmount, bool onHealEffects = true, bool bonusHealing = true, bool ignoreSetTarget = false, bool statistics = true, CustomHealing customHealing = null)
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.owner != Main.myPlayer)
		{
			return false;
		}
		_ = ThoriumMod.mod;
		Player player = Main.player[projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ThoriumPlayer thoriumTarget = target.GetThoriumPlayer();
		int heals = healAmount;
		int selfHeals = 0;
		bool self = player == target;
		customHealing?.Invoke(player, target, ref heals, ref selfHeals);
		if (bonusHealing)
		{
			heals += thoriumPlayer.healBonus;
		}
		if (onHealEffects)
		{
			if (thoriumPlayer.accForgottenCrossNecklace)
			{
				target.AddBuff(ModContent.BuffType<ForgottenCrossNecklaceBuff>(), 60 * ForgottenCrossNecklace.DurationSeconds, false, false);
			}
			if (thoriumPlayer.setBlooming)
			{
				target.AddBuff(ModContent.BuffType<BloomingSetBuff>(), 600, false, false);
			}
			if (thoriumPlayer.setLifeBinder)
			{
				target.AddBuff(ModContent.BuffType<LifeBinderSetBuff>(), 600, false, false);
			}
			if (thoriumPlayer.accVerdantOrnament)
			{
				target.AddBuff(ModContent.BuffType<VerdantOrnamentBuff>(), 300, false, false);
			}
			if (thoriumPlayer.buffDreamWeaversHoodDream)
			{
				target.AddBuff(ModContent.BuffType<DreamWeaversHoodDreamAllyBuff>(), 60, false, false);
			}
			if (!self && thoriumPlayer.honeyHeart && target.statLife <= player.statLife)
			{
				target.AddPVPBuff(48, 300);
			}
			ref int coralShieldCounter = ref thoriumPlayer.setCoralShieldCounter;
			if (!self && target != player && thoriumPlayer.setCoral && coralShieldCounter > 0)
			{
				thoriumPlayer.HandleCoralSetTransfer(thoriumTarget, coralShieldCounter, request: true);
				coralShieldCounter = 0;
			}
			if (!self && thoriumPlayer.accPrydwen)
			{
				selfHeals += Prydwen.Heal;
			}
			if (!self && thoriumPlayer.innerFlame.Active && thoriumPlayer.LowestPlayer != ((Entity)player).whoAmI)
			{
				Projectile.NewProjectile(player.GetSource_Accessory(thoriumPlayer.innerFlame.Item, (string)null), ((Entity)player).Center.X, ((Entity)player).Center.Y - 50f, 0f, 0f, ModContent.ProjectileType<InnerFlamePro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (!self && thoriumPlayer.accAloeLeaf)
			{
				thoriumTarget.SetLifeRecoveryEffect(LifeRecoveryEffectType.AloeLeaf, (short)(60 * AloeLeaf.DurationSeconds), request: true);
			}
			if (!self && thoriumPlayer.accMedicalBag && !thoriumTarget.OutOfCombat)
			{
				thoriumTarget.SetLifeRecoveryEffect(LifeRecoveryEffectType.MedicalBag, (short)(60 * MedicalBag.DurationSeconds), request: true);
			}
			if (!self && thoriumPlayer.accEqualizer)
			{
				thoriumTarget.SetLifeRecoveryEffect(LifeRecoveryEffectType.EqualizerBase, 600, request: true);
				((player.statLife > target.statLife) ? thoriumTarget : thoriumPlayer).SetLifeRecoveryEffect(LifeRecoveryEffectType.Equalizer, 300, request: true);
			}
		}
		if (heals > 0)
		{
			target.HealLife(heals, player, healOverMax: true, statistics);
			thoriumTarget.mostRecentHeal = heals;
			thoriumTarget.mostRecentHealer = ((Entity)player).whoAmI;
			if (!ignoreSetTarget)
			{
				thoriumPlayer.healedTarget = ((Entity)target).whoAmI;
			}
			player.ApplyInteractionNearbyNPCs();
		}
		if (selfHeals > 0)
		{
			player.HealLife(selfHeals);
		}
		if (projectile.penetrate > 0)
		{
			projectile.penetrate--;
		}
		if (projectile.penetrate == 0)
		{
			projectile.Kill();
			return true;
		}
		return false;
	}

	/// <summary>
	/// Checks if target is suitable for healing, and within the given radius around the projectile.
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="healer">The healer</param>
	/// <param name="target">The target</param>
	/// <param name="radius">The radius in pixels to check for suitable players. 0 by default, which means it won't check radius</param>
	/// <param name="canHealPlayer">A method checked for when searching for suitable players. null by default</param>
	/// <param name="specificPlayer">Player whoAmI to heal (could be the healer itself). -1 by default, meaning it will heal all players</param>
	/// <param name="ignoreHealer">Will not check for the healer. specificPlayer overrides this. true by default</param>
	public static bool CanBeHealed(this Projectile projectile, Player healer, Player target, float radius = 0f, Func<Player, bool> canHealPlayer = null, int specificPlayer = -1, bool ignoreHealer = true)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		bool isSpecificPlayer = specificPlayer > -1 && specificPlayer < 255;
		if (!((Entity)target).active || target.dead || target.statLife >= target.statLifeMax2 || (!isSpecificPlayer && ignoreHealer && ((Entity)healer).whoAmI == ((Entity)target).whoAmI) || (isSpecificPlayer && specificPlayer != ((Entity)target).whoAmI) || (canHealPlayer != null && !canHealPlayer(target)) || (healer.team != target.team && healer.team != 0))
		{
			return false;
		}
		if (radius != 0f && ((Entity)target).DistanceSQ(((Entity)projectile).Center) > radius * radius)
		{
			return false;
		}
		return true;
	}

	/// <summary>
	/// Performs healing on player(s) satisfying the CanBeHealed constraints. Also does a simple healing dummy check
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="healAmount">The flat amount healed</param>
	/// <param name="radius">The radius in pixels to check for suitable players. 30 by default</param>
	/// <param name="onHealEffects">If this heal should do "on heal" effects. true by default</param>
	/// <param name="bonusHealing">If bonus heal should be added to healAmount. true by default</param>
	/// <param name="customHealing">A method executed on heal, allows you to change heal amount dynamically. null by default</param>
	/// <param name="canHealPlayer">A method checked for when searching for suitable players. null by default</param>
	/// <param name="specificPlayer">Player whoAmI to heal (could be the healer itself). -1 by default, meaning it will heal all players</param>
	/// <param name="ignoreHealer">Will not check for the healer. specificPlayer overrides this. true by default</param>
	/// <param name="ignoreSetTarget">If true, doesn't set healed target. Useful if self-healing. false by default</param>
	/// <param name="statistics">If false, doesn't register various statistics for the heal</param>
	internal static void ThoriumHeal(this Projectile projectile, int healAmount, float radius = 30f, bool onHealEffects = true, bool bonusHealing = true, CustomHealing customHealing = null, Func<Player, bool> canHealPlayer = null, int specificPlayer = -1, bool ignoreHealer = true, bool ignoreSetTarget = false, bool statistics = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.owner != Main.myPlayer)
		{
			return;
		}
		_ = ThoriumMod.mod;
		Player healer = Main.player[projectile.owner];
		if (specificPlayer > -1 && specificPlayer < 255)
		{
			Player target = Main.player[specificPlayer];
			if (projectile.CanBeHealed(healer, target, radius, canHealPlayer, specificPlayer, ignoreHealer))
			{
				projectile.ThoriumHealTarget(target, healAmount, onHealEffects, bonusHealing, ignoreSetTarget, statistics, customHealing);
			}
		}
		else
		{
			for (int i = 0; i < 255; i++)
			{
				Player target = Main.player[i];
				if (projectile.CanBeHealed(healer, target, radius, canHealPlayer, specificPlayer, ignoreHealer) && projectile.ThoriumHealTarget(target, healAmount, onHealEffects, bonusHealing, ignoreSetTarget, statistics, customHealing))
				{
					break;
				}
			}
		}
		if (projectile.penetrate == 0)
		{
			return;
		}
		ThoriumPlayer thoriumPlayer = healer.GetThoriumPlayer();
		int dummyType = ModContent.NPCType<HealingDummy>();
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC dummy = Main.npc[u];
			if (((Entity)dummy).active && dummy.type == dummyType && !(((Entity)dummy).DistanceSQ(((Entity)projectile).Center) > radius * radius))
			{
				int heals = healAmount;
				if (bonusHealing)
				{
					heals += thoriumPlayer.healBonus;
				}
				thoriumPlayer.AddHPS(heals);
				dummy.life += heals;
				dummy.HealEffect(heals, true);
				if (dummy.localAI[0] <= 0f)
				{
					dummy.localAI[0] = 300f;
				}
				if (projectile.penetrate > 0)
				{
					projectile.penetrate--;
				}
				if (projectile.penetrate == 0)
				{
					projectile.Kill();
					break;
				}
			}
		}
	}

	/// <summary>
	/// Same as projectile.CountsAsClass(DamageClass.Ranged) but shorter.
	/// </summary>
	/// <param name="projectile">The projectile.</param>
	/// <returns>True if ranged or "counts as ranged"</returns>
	public static bool IsRanged(this Projectile projectile)
	{
		return projectile.CountsAsClass(DamageClass.Ranged);
	}

	/// <summary>
	/// Same as projectile.CountsAsClass(DamageClass.Throwing) but shorter.
	/// </summary>
	/// <param name="projectile">The projectile.</param>
	/// <returns>True if thrown or "counts as thrown"</returns>
	public static bool IsThrown(this Projectile projectile)
	{
		return projectile.CountsAsClass(DamageClass.Throwing);
	}

	/// <summary>
	/// Checks if the projectile is hostile, deals damage, and is not blacklisted for modification purposes (such as destruction or slowing).
	/// </summary>
	/// <param name="projectile">The projectile.</param>
	/// <returns>True if hostile and modifiable</returns>
	public static bool IsHostileAndModifiable(this Projectile projectile)
	{
		if (projectile.hostile && projectile.damage > 0 && projectile.type != 923 && Sets.FallingBlockTileItem[projectile.type] == null)
		{
			return !TentacleArmBase.IsTentacleProj(projectile.type);
		}
		return false;
	}

	/// <summary>
	/// Moves the projectile in a sine wave pattern around it's original velocity, given a timer, the amplitude and the length of each step through the wave.
	/// </summary>
	/// <param name="projectile">The projectile to move.</param>
	/// <param name="timer">The timer used to calculate the wave movement.</param>
	/// <param name="amplitude">The wave's amplitude. Larger values will make the projectile move faster overall.</param>
	/// <param name="waveStep">The wave's length modifier. Values between PI and 2PI will have strange effects.</param>
	/// <param name="firstTick">If it is the first tick of the wave movement. The method then uses the projectile velocity as the center of the wave.</param>
	/// <param name="changeDirection">Allows modifying the original velocity of the projectile.</param>
	/// <param name="reverseWave">Whether to reverse the wave's motion this iteration.</param>
	public static void SineWaveMovement(this Projectile projectile, float timer, float amplitude, float waveStep, bool firstTick, Action<Projectile> changeDirection = null, bool reverseWave = false)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		float time = timer * waveStep;
		float curHeight = (float)Math.Sin(time) * amplitude;
		float realSpeed;
		float realRot;
		if (firstTick)
		{
			realSpeed = ((Vector2)(ref ((Entity)projectile).velocity)).Length();
			realRot = Utils.ToRotation(((Entity)projectile).velocity);
		}
		else
		{
			float heightDiff = curHeight - (float)Math.Sin(time - waveStep) * amplitude;
			realSpeed = (float)Math.Sqrt(((Vector2)(ref ((Entity)projectile).velocity)).LengthSquared() - heightDiff * heightDiff);
			realRot = Utils.ToRotation(Utils.RotatedBy(((Entity)projectile).velocity, (double)(0f - Utils.ToRotation(new Vector2(realSpeed, heightDiff))), default(Vector2)));
		}
		if (changeDirection != null)
		{
			((Entity)projectile).velocity = Utils.ToRotationVector2(realRot) * realSpeed;
			changeDirection(projectile);
			realRot = Utils.ToRotation(((Entity)projectile).velocity);
			realSpeed = ((Vector2)(ref ((Entity)projectile).velocity)).Length();
		}
		if (reverseWave)
		{
			amplitude *= -1f;
			curHeight *= -1f;
		}
		((Entity)projectile).velocity = Utils.RotatedBy(new Vector2(realSpeed, (float)Math.Sin(time + waveStep) * amplitude - curHeight), (double)realRot, default(Vector2));
		projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
	}

	public static NPC FindNearestNPC(this Projectile projectile, float maxRange, bool absoluteDistance = true, bool ignoreDontTakeDamage = false, Func<NPC, bool> isValidTarget = null)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		NPC nearest = null;
		if (!absoluteDistance)
		{
			maxRange *= maxRange;
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)projectile, ignoreDontTakeDamage) && (isValidTarget == null || isValidTarget(npc)))
			{
				float currentDistance = ((!absoluteDistance) ? ((Entity)projectile).DistanceSQ(((Entity)npc).Center) : (Math.Abs(((Entity)projectile).Center.X - ((Entity)npc).Center.X) + Math.Abs(((Entity)projectile).Center.Y - ((Entity)npc).Center.Y)));
				if (currentDistance < maxRange && ((Entity)(object)projectile).CanHitLine((Entity)(object)npc))
				{
					maxRange = currentDistance;
					nearest = npc;
				}
			}
		}
		return nearest;
	}

	public static void HomeInOnTarget(this Projectile projectile, Entity target, float maxVelocity, float velocityWeight = 1f / 21f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 direction = target.Center - ((Entity)projectile).Center;
		direction *= maxVelocity / ((Vector2)(ref direction)).Length();
		((Entity)projectile).velocity = ((Entity)projectile).velocity * (1f - velocityWeight);
		((Entity)projectile).velocity = ((Entity)projectile).velocity + direction * velocityWeight;
	}

	/// <summary>
	/// Utility for minion AI that handles a custom stuck timer for when the X coordinate doesn't change for a given duration.
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="restingX">The X coordinate of the idle location (to not increment the timer when near that)</param>
	/// <param name="stuckTimer">The timer</param>
	/// <param name="stuckTimerMax">&gt;The maximum duration</param>
	/// <returns>Returns true if the timer overflows</returns>
	public static bool HandleStuck(this Projectile projectile, float restingX, ref int stuckTimer, int stuckTimerMax)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)projectile).position.X == ((Entity)projectile).oldPosition.X && Math.Abs(((Entity)projectile).Center.X - restingX) >= 50f)
		{
			stuckTimer++;
			if (stuckTimer >= stuckTimerMax)
			{
				stuckTimer = 0;
				return true;
			}
		}
		else if (stuckTimer >= 2)
		{
			stuckTimer -= 2;
		}
		return false;
	}

	/// <summary>
	/// Calculates simple collision with NPCs, and manages two sets of collections pertaining to them so that damage related code runs properly.
	/// <para>Requires persistent collections for hitTargets and foundTargets, and the method to be called in any AI hook only once (per tick).</para>
	/// <para>This method only works on several assumptions:</para>
	/// <para>* local immunity is used, so that the first contact is a guaranteed hit</para>
	/// <para>* ignoreWater is set to true</para>
	/// <para>* it uses generic "damage through contact" code, and not special laser code (last prism)</para>
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="hitTargets">The collection of NPC indexes it has already hit and should be excluded</param>
	/// <param name="foundTargets">The collection of NPC indexes from the last method call to then add to hitTargets</param>
	/// <param name="max">The amount of NPCs it can hit before killing itself</param>
	/// <param name="condition">Custom condition to check for the NPC before setting it as a suitable target. If null, counts as true.</param>
	/// <returns>True if target count is atleast max (which kills itself)</returns>
	public static bool HandleChaining(this Projectile projectile, ICollection<int> hitTargets, ICollection<int> foundTargets, int max, Func<NPC, bool> condition = null)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		foreach (int f in foundTargets)
		{
			if (!hitTargets.Contains(f))
			{
				hitTargets.Add(f);
			}
		}
		foundTargets.Clear();
		Rectangle hitbox = default(Rectangle);
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && !npc.dontTakeDamage && (!projectile.friendly || !npc.townNPC))
			{
				((Rectangle)(ref hitbox))._002Ector((int)(((Entity)projectile).position.X + ((Entity)projectile).velocity.X), (int)(((Entity)projectile).position.Y + ((Entity)projectile).velocity.Y), ((Entity)projectile).width, ((Entity)projectile).height);
				ProjectileLoader.ModifyDamageHitbox(projectile, ref hitbox);
				if (projectile.Colliding(hitbox, ((Entity)npc).Hitbox) && (condition == null || condition(npc)))
				{
					foundTargets.Add(i);
				}
			}
		}
		if (hitTargets.Count >= max)
		{
			projectile.Kill();
			return true;
		}
		return false;
	}

	/// <summary>
	/// Rewritten "Magic Missile" AI that is MP-friendly.
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="homing">bool signifying if it currently homes, and set to false if homing stops. This bool should be net-synced</param>
	/// <param name="channelSpeed">speed used when homing is true</param>
	/// <param name="releaseSpeed">speed used when homing is false</param>
	/// <returns>true if projectile is killed due to no available post-homing vector</returns>
	public static bool MagicMissileAI(this Projectile projectile, ref bool homing, float channelSpeed, float releaseSpeed)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[projectile.owner];
		if (homing && player.TryGetMousePosition(out var mousePosition))
		{
			if (player.channel)
			{
				Vector2 toMouse = mousePosition - ((Entity)projectile).Center;
				if (((Vector2)(ref toMouse)).Length() > channelSpeed)
				{
					((Vector2)(ref toMouse)).Normalize();
					toMouse *= channelSpeed;
				}
				((Entity)projectile).velocity = toMouse;
			}
			else if (Main.myPlayer == projectile.owner)
			{
				homing = false;
				projectile.netUpdate = true;
				Vector2 direction = mousePosition - ((Entity)projectile).Center;
				float length = ((Vector2)(ref direction)).Length();
				if (length == 0f)
				{
					direction = ((Entity)projectile).Center - ((Entity)player).Center;
					length = ((Vector2)(ref direction)).Length();
				}
				if (length == 0f)
				{
					projectile.Kill();
					return true;
				}
				((Vector2)(ref direction)).Normalize();
				direction = (((Entity)projectile).velocity = direction * releaseSpeed);
			}
		}
		return false;
	}

	/// <summary>
	/// Called in projectile AI to fix overlap between other projectiles of the same type (or specified)
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="spacingMult">Multiplier to projectile width used for spacing</param>
	/// <param name="idleAccel">How fast it "bumps away"</param>
	/// <param name="types">Optional list of projectiles to not overlap with (defaults to its own type)</param>
	public static void FixProjectileOverlap(this Projectile projectile, float spacingMult, float idleAccel, params int[] types)
	{
		for (int k = 0; k < Main.maxProjectiles; k++)
		{
			Projectile otherProj = Main.projectile[k];
			if (k != ((Entity)projectile).whoAmI && ((Entity)otherProj).active && otherProj.owner == projectile.owner && ((types.Length == 0) ? (otherProj.type == projectile.type) : (Array.IndexOf(types, otherProj.type) > -1)) && Math.Abs(((Entity)projectile).position.X - ((Entity)otherProj).position.X) + Math.Abs(((Entity)projectile).position.Y - ((Entity)otherProj).position.Y) < (float)((Entity)projectile).width * spacingMult)
			{
				if (((Entity)projectile).position.X < ((Entity)otherProj).position.X)
				{
					((Entity)projectile).velocity.X -= idleAccel;
				}
				else
				{
					((Entity)projectile).velocity.X += idleAccel;
				}
				if (((Entity)projectile).position.Y < ((Entity)otherProj).position.Y)
				{
					((Entity)projectile).velocity.Y -= idleAccel;
				}
				else
				{
					((Entity)projectile).velocity.Y += idleAccel;
				}
			}
		}
	}

	/// <summary>
	/// Makes the projectile revert its X / Y velocity depending on collision. Has to be called on the `OnTileCollide` method for projectiles.
	/// </summary>
	/// <param name="projectile">The projectile.</param>
	/// <param name="oldVelocity">The old velocity of the projectile before collision.</param>
	/// <param name="maxBounces">The maximum amount of bounces the projectile can do.</param>
	/// <param name="currentBounces">The current amount of bounces, which will be increased on successful bounce.</param>
	/// <param name="bouncyness">The bounciness factor. Defaults to 1f.</param>
	public static bool Bounce(this Projectile projectile, Vector2 oldVelocity, int maxBounces, ref int currentBounces, float bouncyness = 1f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (currentBounces < maxBounces)
		{
			currentBounces++;
			projectile.Bounce(oldVelocity);
			return false;
		}
		return true;
	}

	/// <summary>
	/// Makes the projectile revert its X / Y velocity depending on collision. Has to be called on the `OnTileCollide` method for projectiles.
	/// </summary>
	/// <param name="projectile">The projectile.</param>
	/// <param name="oldVelocity">The old velocity of the projectile before collision.</param>
	/// <param name="bouncyness">The bounciness factor. Defaults to 1f.</param>
	public static void Bounce(this Projectile projectile, Vector2 oldVelocity, float bouncyness = 1f)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)projectile).velocity.X != oldVelocity.X)
		{
			((Entity)projectile).velocity.X = (0f - oldVelocity.X) * bouncyness;
		}
		if (((Entity)projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)projectile).velocity.Y = (0f - oldVelocity.Y) * bouncyness;
		}
	}

	/// <summary>
	/// Despawns a projectile by calling Kill(). Includes netcode if called from the client. Treat it like a "request despawn".
	/// </summary>
	/// <param name="projectile">The projectile</param>
	public static void Despawn(this Projectile projectile)
	{
		if (Main.netMode == 1)
		{
			ThoriumGlobalPro global = projectile.GetGlobalProjectile<ThoriumGlobalPro>();
			if (!global.clientRequestedDespawn)
			{
				global.clientRequestedDespawn = true;
				ThoriumNetHandler.RequestProjectileDespawnSend(projectile);
			}
		}
		else
		{
			projectile.Kill();
		}
	}

	/// <summary>
	/// Version of Projectile.NewProjectile that can be used clientside, used mainly to request a spawn of a hostile projectile in multiplayer on the client
	/// </summary>
	public static void Spawn(Vector2 position, Vector2 velocity, int type, int damage = 0, float ai0 = 0f, float ai1 = 0f)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 1)
		{
			ThoriumNetHandler.RequestProjectileSpawnSend(position, type, velocity, velocity.X != 0f, velocity.Y != 0f, damage, damage != 0, ai0, ai0 != 0f, ai1, ai1 != 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)new EntitySource_Misc("Clientside request to spawn Projectile"), position, velocity, type, damage, 0f, Main.myPlayer, ai0, ai1, 0f);
		}
	}

	/// <summary>
	/// Version of Projectile.NewProjectile that can be used clientside, used mainly to request a spawn of a hostile projectile in multiplayer on the client
	/// </summary>
	public static void Spawn(float posX, float posY, float velX, float velY, int type, int damage = 0, float ai0 = 0f, float ai1 = 0f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Spawn(new Vector2(posX, posY), new Vector2(velX, velY), type, damage, ai0, ai1);
	}

	/// <summary>
	/// Syncs the projectile through the net, as long as the current client is the owner. Use in conjunction with NewProjectileQuiet, or in non-AI related hooks as netUpdate = true only works there.
	/// </summary>
	/// <param name="projectile"></param>
	public static void NetSync(this Projectile projectile)
	{
		projectile.netUpdate = (projectile.netUpdate2 = false);
		if (projectile.netSpam < 60)
		{
			projectile.netSpam += 5;
		}
		if (Main.netMode != 0 && projectile.owner == Main.myPlayer)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, projectile.identity, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	/// <summary>
	/// Gets a projectile given its owner ID, its identity ID, and its type ID.
	/// </summary>
	/// <param name="owner">The owner to check</param>
	/// <param name="identity">The identity to check</param>
	/// <param name="type">The type to check</param>
	/// <param name="index">The index ("whoAmI") of the found projectile. Main.maxProjectiles if returning null.</param>
	/// <returns>Returns null if not found.</returns>
	public static Projectile NetGetProjectile(int owner, int identity, int type, out int index)
	{
		for (short i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == owner && proj.identity == identity && proj.type == type)
			{
				index = i;
				return proj;
			}
		}
		index = Main.maxProjectiles;
		return null;
	}

	/// <summary>
	/// Spawns a constant amount of dust on the center of a point
	/// Used for "dust beams" and other similar effects
	/// </summary>
	public static void HandleDustCentered(Vector2 radiusCenter, int amount, Vector2 dustVelocity, int radiusWidth, int radiusHeight, int type, int alpha, float scale)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		for (int count = 0; count < amount; count++)
		{
			float xCount = dustVelocity.X / 3f * (float)count;
			float yCount = dustVelocity.Y / 3f * (float)count;
			int currentDust = Dust.NewDust(radiusCenter, radiusWidth, radiusHeight, type, 0f, 0f, alpha, default(Color), scale);
			Main.dust[currentDust].position.X = radiusCenter.X - xCount;
			Main.dust[currentDust].position.Y = radiusCenter.Y - yCount;
			Dust obj = Main.dust[currentDust];
			obj.velocity *= 0f;
			Main.dust[currentDust].noGravity = true;
		}
	}

	/// <summary>
	/// Spawns a collection of dust around a point that appears to burst outwards randomly
	/// </summary>
	public static void HandleDustBurstBasic(Vector2 radiusCenter, int amount, int radiusBounds, float radiusIntensity, int type, int alpha, float scale, bool noGravity, bool noLight)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < amount; k++)
		{
			Dust obj = Dust.NewDustDirect(radiusCenter, radiusBounds, radiusBounds, type, Utils.NextFloat(Main.rand, 0f - radiusIntensity, radiusIntensity), Utils.NextFloat(Main.rand, 0f - radiusIntensity, radiusIntensity), alpha, default(Color), scale);
			obj.noGravity = noGravity;
			obj.noLight = noLight;
		}
	}

	/// <summary>
	/// Spawns a collection of dust around a point that appears to burst outwards randomly
	/// Differs from 'Basic' by allowing you to specify height, width, and 4 directional choices for velocity
	/// </summary>
	public static void HandleDustBurstAdvanced(Vector2 radiusCenter, int amount, int radiusWidth, int radiusHeight, float radiusLeft, float radiusRight, float radiusDown, float radiusUp, int type, int alpha, float scale, bool noGravity, bool noLight)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < amount; k++)
		{
			Dust obj = Dust.NewDustDirect(radiusCenter, radiusWidth, radiusHeight, type, Utils.NextFloat(Main.rand, radiusLeft, radiusRight), Utils.NextFloat(Main.rand, radiusUp, radiusDown), alpha, default(Color), scale);
			obj.noGravity = noGravity;
			obj.noLight = noLight;
		}
	}

	/// <summary>
	/// Spawns a collection of dust around a point that appears to burst out in a circle / oval shape
	/// </summary>
	public static void HandleDustCircle(Vector2 radiusCenter, Vector2 radiusVelocity, int amount, float radiusInnerBounds, float radiusIntensity, int type, int alpha, float scale)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		float maxAmount = amount;
		for (int currentAmount = 0; (float)currentAmount < maxAmount; currentAmount++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)currentAmount * ((float)Math.PI * 2f / maxAmount)), default(Vector2)) * new Vector2(radiusInnerBounds, radiusInnerBounds);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(radiusVelocity), default(Vector2));
			int num104 = Dust.NewDust(radiusCenter, 0, 0, type, 0f, 0f, alpha, default(Color), scale);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = radiusCenter + vector12;
			Main.dust[num104].velocity = radiusVelocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * radiusIntensity;
		}
	}

	/// <summary>
	/// Spawns a collection of dust around a point that then appears to be "absorbed"
	/// </summary>
	public static void HandleDustAbsorb(Vector2 radiusCenter, int amount, int radiusBounds, int radiusWidth, int radiusHeight, int type, int alpha, float scale)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < amount; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-radiusBounds, radiusBounds + 1), (float)Main.rand.Next(-radiusBounds, radiusBounds + 1));
			Dust obj = Dust.NewDustDirect(radiusCenter + offset, radiusWidth, radiusHeight, type, 0f, 0f, 0, default(Color), scale);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}
}
