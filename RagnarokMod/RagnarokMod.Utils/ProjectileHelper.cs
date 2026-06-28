using System;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using RagnarokMod.Buffs;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.NPCs;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace RagnarokMod.Utils;

public static class ProjectileHelper
{
	internal delegate void CustomHealing(Player player, Player target, ref int heals, ref int selfHeals);

	private static bool ThoriumHealTarget(this Projectile projectile, Player target, int healAmount, bool onHealEffects = true, bool bonusHealing = true, bool ignoreSetTarget = false, bool statistics = true, CustomHealing customHealing = null)
	{
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.owner != Main.myPlayer)
		{
			return false;
		}
		Player player = Main.player[projectile.owner];
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ThoriumPlayer thoriumTarget = PlayerHelper.GetThoriumPlayer(target);
		RagnarokModPlayer ragnarokModPlayer = player.GetRagnarokModPlayer();
		RagnarokModPlayer ragnarokModTarget = target.GetRagnarokModPlayer();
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
			foreach (Action<Player, Player> effect in RagnarokModPlayer.OnHealEffects)
			{
				effect(player, target);
			}
			if (thoriumPlayer.accForgottenCrossNecklace)
			{
				target.AddBuff(ModContent.BuffType<ForgottenCrossNecklaceBuff>(), 900, false, false);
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
			if (ragnarokModPlayer.leviathanHeart && !thoriumPlayer.darkAura)
			{
				target.AddBuff(ModContent.BuffType<LeviathanHeartBubble>(), 300, true, false);
			}
			if (!self && thoriumPlayer.honeyHeart && target.statLife <= player.statLife)
			{
				PlayerHelper.AddPVPBuff(target, 48, 300);
			}
			ref int coralShieldCounter = ref thoriumPlayer.setCoralShieldCounter;
			if (!self && target != player && thoriumPlayer.setCoral && coralShieldCounter > 0)
			{
				thoriumPlayer.HandleCoralSetTransfer(thoriumTarget, coralShieldCounter, true);
				coralShieldCounter = 0;
			}
			if (!self && ((ItemWrapper)(ref thoriumPlayer.innerFlame)).Active && thoriumPlayer.LowestPlayer != ((Entity)player).whoAmI)
			{
				Projectile.NewProjectile(player.GetSource_Accessory(((ItemWrapper)(ref thoriumPlayer.innerFlame)).Item, (string)null), ((Entity)player).Center.X, ((Entity)player).Center.Y - 50f, 0f, 0f, ModContent.ProjectileType<InnerFlamePro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (thoriumPlayer.accAloeLeaf)
			{
				thoriumTarget.SetLifeRecoveryEffect((LifeRecoveryEffectType)2, (short)600, true);
			}
			if (thoriumPlayer.accMedicalBag && !thoriumTarget.OutOfCombat)
			{
				thoriumTarget.SetLifeRecoveryEffect((LifeRecoveryEffectType)4, (short)300, true);
			}
			if (!self && thoriumPlayer.accEqualizer)
			{
				((player.statLife > target.statLife) ? thoriumTarget : thoriumPlayer).SetLifeRecoveryEffect((LifeRecoveryEffectType)6, (short)300, true);
			}
		}
		if (heals > 0)
		{
			PlayerHelper.HealLife(target, heals, player, true, statistics);
			thoriumTarget.mostRecentHeal = heals;
			thoriumTarget.mostRecentHealer = ((Entity)player).whoAmI;
			if (!ignoreSetTarget)
			{
				thoriumPlayer.healedTarget = ((Entity)target).whoAmI;
			}
			PlayerHelper.ApplyInteractionNearbyNPCs(player);
		}
		if (selfHeals > 0)
		{
			PlayerHelper.HealLife(player, selfHeals, (Player)null, true, true);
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

	public static bool CanBeHealed(this Projectile projectile, Player healer, Player target, float radius = 0f, Func<Player, bool> canHealPlayer = null, int specificPlayer = -1, bool ignoreHealer = true)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		bool isSpecificPlayer = specificPlayer > -1 && specificPlayer < 255;
		return ((Entity)target).active && !target.dead && target.statLife < target.statLifeMax2 && (isSpecificPlayer || !ignoreHealer || ((Entity)healer).whoAmI != ((Entity)target).whoAmI) && (!isSpecificPlayer || specificPlayer == ((Entity)target).whoAmI) && (canHealPlayer == null || canHealPlayer(target)) && (healer.team == target.team || healer.team == 0) && (radius == 0f || ((Entity)target).DistanceSQ(((Entity)projectile).Center) <= radius * radius);
	}

	internal static void ThoriumHeal(this Projectile projectile, int healAmount, float radius = 30f, bool onHealEffects = true, bool bonusHealing = true, CustomHealing customHealing = null, Func<Player, bool> canHealPlayer = null, int specificPlayer = -1, bool ignoreHealer = true, bool ignoreSetTarget = false, bool statistics = true)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.owner != Main.myPlayer)
		{
			return;
		}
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
				Player target2 = Main.player[i];
				if (projectile.CanBeHealed(healer, target2, radius, canHealPlayer, specificPlayer, ignoreHealer) && projectile.ThoriumHealTarget(target2, healAmount, onHealEffects, bonusHealing, ignoreSetTarget, statistics, customHealing))
				{
					break;
				}
			}
		}
		if (projectile.penetrate == 0)
		{
			return;
		}
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(healer);
		int dummyType = ModContent.NPCType<HealingDummy>();
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC dummy = Main.npc[u];
			if (((Entity)dummy).active && dummy.type == dummyType && ((Entity)dummy).DistanceSQ(((Entity)projectile).Center) <= radius * radius)
			{
				int heals = healAmount;
				if (bonusHealing)
				{
					heals += thoriumPlayer.healBonus;
				}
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

	public static bool IsRanged(this Projectile projectile)
	{
		return projectile.CountsAsClass(DamageClass.Ranged);
	}

	public static bool IsThrown(this Projectile projectile)
	{
		return projectile.CountsAsClass(DamageClass.Throwing) || projectile.CountsAsClass((DamageClass)(object)ModContent.GetInstance<RogueDamageClass>()) || projectile.CountsAsClass((DamageClass)(object)ModContent.GetInstance<ThoriumRogueClass>());
	}

	public static void SineWaveMovement(this Projectile projectile, float timer, float amplitude, float waveStep, bool firstTick, Action<Projectile> changeDirection = null, bool reverseWave = false)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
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
			realRot = Utils.ToRotation(Utils.RotatedBy(((Entity)projectile).velocity, 0.0 - (double)Utils.ToRotation(new Vector2(realSpeed, heightDiff)), default(Vector2)));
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
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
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

	public static NPC FindNearestNPCIgnoreTiles(this Projectile projectile, float maxRange, bool absoluteDistance = true, bool ignoreDontTakeDamage = false, Func<NPC, bool> isValidTarget = null)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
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
				if (currentDistance < maxRange)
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Vector2 direction = target.Center - ((Entity)projectile).Center;
		direction *= maxVelocity / ((Vector2)(ref direction)).Length();
		((Entity)projectile).velocity = ((Entity)projectile).velocity * (1f - velocityWeight);
		((Entity)projectile).velocity = ((Entity)projectile).velocity + direction * velocityWeight;
	}

	public static bool HandleStuck(this Projectile projectile, float restingX, ref int stuckTimer, int stuckTimerMax)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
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

	public static void StickyProjAI(this Projectile projectile, int timeLeft, bool findNewNPC = false)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.ai[0] != 1f)
		{
			return;
		}
		bool killProj = false;
		bool spawnDust = false;
		projectile.tileCollide = false;
		projectile.localAI[0] += 1f;
		if (projectile.localAI[0] % 30f == 0f)
		{
			spawnDust = true;
		}
		int npcIndex = (int)projectile.ai[1];
		NPC npc = Main.npc[npcIndex];
		if (projectile.localAI[0] >= (float)(60 * timeLeft))
		{
			killProj = true;
		}
		else if (!CalamityUtils.WithinBounds(npcIndex, Main.maxNPCs))
		{
			killProj = true;
		}
		else if (((Entity)npc).active && !npc.dontTakeDamage)
		{
			((Entity)projectile).Center = ((Entity)npc).Center - ((Entity)projectile).velocity * 2f;
			projectile.gfxOffY = npc.gfxOffY;
			if (spawnDust)
			{
				npc.HitEffect(0, 1.0, (bool?)null);
			}
		}
		else
		{
			killProj = true;
		}
		if (killProj)
		{
			if (findNewNPC)
			{
				projectile.ai[0] = 0f;
			}
			else
			{
				projectile.Kill();
			}
		}
	}

	public static void ModifyHitNPCSticky(this Projectile projectile, int maxStick)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[projectile.owner];
		Rectangle myRect = ((Entity)projectile).Hitbox;
		if (projectile.owner != Main.myPlayer)
		{
			return;
		}
		for (int npcIndex = 0; npcIndex < Main.maxNPCs; npcIndex++)
		{
			NPC npc = Main.npc[npcIndex];
			if (!((Entity)npc).active || npc.dontTakeDamage || ((!projectile.friendly || (npc.friendly && (npc.type != 22 || projectile.owner >= 255 || !player.killGuide) && (npc.type != 54 || projectile.owner >= 255 || !player.killClothier))) && (!projectile.hostile || !npc.friendly || npc.dontTakeDamageFromHostiles)) || (projectile.owner >= 0 && npc.immune[projectile.owner] != 0 && projectile.maxPenetrate != 1) || (!npc.noTileCollide && projectile.ownerHitCheck))
			{
				continue;
			}
			bool stickingToNPC;
			if (npc.type == 414)
			{
				Rectangle rect = ((Entity)npc).Hitbox;
				int crawltipedeHitboxMod = 8;
				rect.X -= crawltipedeHitboxMod;
				rect.Y -= crawltipedeHitboxMod;
				rect.Width += crawltipedeHitboxMod * 2;
				rect.Height += crawltipedeHitboxMod * 2;
				stickingToNPC = projectile.Colliding(myRect, rect);
			}
			else
			{
				stickingToNPC = projectile.Colliding(myRect, ((Entity)npc).Hitbox);
			}
			if (!stickingToNPC)
			{
				continue;
			}
			if (npc.reflectsProjectiles && projectile.CanBeReflected())
			{
				npc.ReflectProjectile(projectile);
				break;
			}
			projectile.ai[0] = 1f;
			projectile.ai[1] = npcIndex;
			((Entity)projectile).velocity = ((Entity)npc).Center - ((Entity)projectile).Center;
			projectile.netUpdate = true;
			Point[] array2 = (Point[])(object)new Point[maxStick];
			int projCount = 0;
			for (int projIndex = 0; projIndex < Main.maxProjectiles; projIndex++)
			{
				Projectile proj = Main.projectile[projIndex];
				if (projIndex != ((Entity)projectile).whoAmI && ((Entity)proj).active && proj.owner == Main.myPlayer && proj.type == projectile.type && proj.ai[0] == 1f && proj.ai[1] == (float)npcIndex)
				{
					array2[projCount++] = new Point(projIndex, proj.timeLeft);
					if (projCount >= array2.Length)
					{
						break;
					}
				}
			}
			if (projCount < array2.Length)
			{
				continue;
			}
			int stuckProjAmt = 0;
			for (int i = 1; i < array2.Length; i++)
			{
				if (array2[i].Y < array2[stuckProjAmt].Y)
				{
					stuckProjAmt = i;
				}
			}
			Main.projectile[array2[stuckProjAmt].X].Kill();
		}
	}

	public static bool HandleChaining(this Projectile projectile, ICollection<int> hitTargets, ICollection<int> foundTargets, int max, Func<NPC, bool> condition = null)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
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
				((Rectangle)(ref hitbox))._002Ector(Convert.ToInt32(((Entity)projectile).position.X + ((Entity)projectile).velocity.X), Convert.ToInt32(((Entity)projectile).position.Y + ((Entity)projectile).velocity.Y), ((Entity)projectile).width, ((Entity)projectile).height);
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

	public static bool MagicMissileAI(this Projectile projectile, ref bool homing, float channelSpeed, float releaseSpeed)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[projectile.owner];
		Vector2 mousePosition = default(Vector2);
		if (homing && PlayerHelper.TryGetMousePosition(player, ref mousePosition))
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

	public static void FixProjectileOverlap(this Projectile projectile, float spacingMult, float idleAccel, params int[] types)
	{
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile otherProj = Main.projectile[i];
			if (i != ((Entity)projectile).whoAmI && ((Entity)otherProj).active && otherProj.owner == projectile.owner && ((types.Length == 0) ? (otherProj.type == projectile.type) : (Array.IndexOf(types, otherProj.type) > -1)) && Math.Abs(((Entity)projectile).position.X - ((Entity)otherProj).position.X) + Math.Abs(((Entity)projectile).position.Y - ((Entity)otherProj).position.Y) < (float)((Entity)projectile).width * spacingMult)
			{
				if (((Entity)projectile).position.X < ((Entity)otherProj).position.X)
				{
					((Entity)projectile).velocity.X = ((Entity)projectile).velocity.X - idleAccel;
				}
				else
				{
					((Entity)projectile).velocity.X = ((Entity)projectile).velocity.X + idleAccel;
				}
				if (((Entity)projectile).position.Y < ((Entity)otherProj).position.Y)
				{
					((Entity)projectile).velocity.Y = ((Entity)projectile).velocity.Y - idleAccel;
				}
				else
				{
					((Entity)projectile).velocity.Y = ((Entity)projectile).velocity.Y + idleAccel;
				}
			}
		}
	}

	public static bool Bounce(this Projectile projectile, Vector2 oldVelocity, int maxBounces, ref int currentBounces, float bouncyness = 1f)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (currentBounces < maxBounces)
		{
			currentBounces++;
			projectile.Bounce(oldVelocity);
			return false;
		}
		return true;
	}

	public static void Bounce(this Projectile projectile, Vector2 oldVelocity, float bouncyness = 1f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)projectile).velocity.X != oldVelocity.X)
		{
			((Entity)projectile).velocity.X = (0f - oldVelocity.X) * bouncyness;
		}
		if (((Entity)projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)projectile).velocity.Y = (0f - oldVelocity.Y) * bouncyness;
		}
	}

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
}
