using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Sheaths;

/// <summary>
/// Tracks timers and active status of the current sheath
/// </summary>
public class SheathTracker
{
	private int animTimerMax;

	private int animTimer;

	private int timer;

	private int hitCount;

	/// <summary>
	/// 1f == just started<br />
	/// 0f == just ended/no swing happened
	/// </summary>
	public float SwingProgress
	{
		get
		{
			if (animTimerMax <= 0)
			{
				return 0f;
			}
			return 1f - (float)animTimer / (float)animTimerMax;
		}
	}

	private int ActiveType { get; set; } = -1;

	public bool HasEquipped => ActiveType > -1;

	public bool FirstHit => hitCount == 0;

	public Player Player { get; init; }

	private void Reset()
	{
		hitCount = (animTimerMax = (animTimer = (timer = 0)));
	}

	public SheathTracker(Player player)
	{
		Player = player;
		Reset();
	}

	public void StartAnimationTime(int time)
	{
		animTimerMax = (animTimer = time);
		if (HasEquipped)
		{
			int maxTimer = SheathDataLoader.Get(ActiveType).Cooldown;
			if (timer < maxTimer)
			{
				timer = 0;
			}
		}
		else
		{
			timer = 0;
		}
	}

	public void UpdateCooldown()
	{
		if (!HasEquipped || !SheathData.ValidItem(Player.HeldItem))
		{
			Reset();
			return;
		}
		if (animTimer > 0)
		{
			animTimer--;
			if (animTimer == 0 && hitCount > 0)
			{
				Reset();
			}
		}
		SheathDataLoader.Get(ActiveType).HandleStrikeCooldown(Player, ref timer);
	}

	public void ModifyDamage(NPC target, ref HitModifiers modifiers)
	{
		if (HasEquipped)
		{
			SheathData data = SheathDataLoader.Get(ActiveType);
			if (data.CanTriggerStrike(Player, target, timer) && data.PreApplyDamageFormula(Player, target, ref modifiers, hitCount))
			{
				ApplyDamageFormula(target, ref modifiers, data);
			}
		}
	}

	public void ApplyDamageFormula<T>(NPC target, ref HitModifiers modifiers, bool ignoreHitCount = false, bool countAsCrit = true) where T : SheathData
	{
		ApplyDamageFormula(target, ref modifiers, SheathDataLoader.Get<T>(), ignoreHitCount, countAsCrit);
	}

	public void ApplyDamageFormula(NPC target, ref HitModifiers modifiers, SheathData data, bool ignoreHitCount = false, bool countAsCrit = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		ref MultipliableFloat damageVariationScale = ref modifiers.DamageVariationScale;
		damageVariationScale *= 0f;
		float damageMult = 1f;
		float crit = Math.Min(100f, Player.HeldItem.CountsAsClass(DamageClass.Melee) ? ((float)Player.GetWeaponCrit(Player.HeldItem)) : Player.GetTotalCritChance(DamageClass.Melee));
		float speed = Player.GetTotalAttackSpeed(DamageClass.Melee);
		damageMult += crit / 100f;
		float innateSpeedDiff = (float)ContentSamples.ItemsByType[Player.HeldItem.type].useAnimation / (float)Player.HeldItem.useAnimation;
		if (innateSpeedDiff > 1f)
		{
			damageMult += innateSpeedDiff - 1f;
		}
		if (speed > 1f)
		{
			damageMult += speed - 1f;
		}
		if (!ignoreHitCount && hitCount > 0)
		{
			damageMult *= MathF.Pow(data.MultihitPenalty, hitCount);
		}
		float damageBonus = data.DamageMultiplier;
		damageBonus *= damageMult;
		damageBonus -= 1f;
		damageBonus = Math.Max(damageBonus, 0f);
		ref AddableFloat scalingBonusDamage = ref modifiers.ScalingBonusDamage;
		scalingBonusDamage += damageBonus;
		if (countAsCrit)
		{
			((HitModifiers)(ref modifiers)).SetCrit();
			ref StatModifier critDamage = ref modifiers.CritDamage;
			critDamage -= 1f;
		}
		else
		{
			((HitModifiers)(ref modifiers)).DisableCrit();
		}
	}

	public void Strike(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (HasEquipped)
		{
			SheathData data = SheathDataLoader.Get(ActiveType);
			if (data.CanTriggerStrike(Player, target, timer))
			{
				data.Strike(Player, target, hit, damageDone, hitCount);
				hitCount++;
			}
		}
	}

	public bool IsSheathStrike(NPC target)
	{
		if (!HasEquipped)
		{
			return false;
		}
		return SheathDataLoader.Get(ActiveType).CanTriggerStrike(Player, target, timer);
	}

	public void SetActive<T>() where T : SheathData
	{
		ActiveType = SheathDataLoader.GetID<T>();
	}

	public void SetActive(SheathData data)
	{
		ActiveType = SheathDataLoader.GetID(data);
	}

	public void ResetActive()
	{
		ActiveType = -1;
	}
}
