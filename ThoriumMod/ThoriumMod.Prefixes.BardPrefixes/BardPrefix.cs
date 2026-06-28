using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace ThoriumMod.Prefixes.BardPrefixes;

/// <summary>
/// Inheriting classes need to implement a default constructor using the base ctor
/// </summary>
public abstract class BardPrefix : ModPrefix
{
	/// <summary>
	/// Contains the prefix types of all registered bard prefixes
	/// </summary>
	internal static List<int> BardPrefixes;

	internal float damageMult = 1f;

	internal float shootSpeedMult = 1f;

	internal float useTimeMult = 1f;

	internal int durationBonus;

	internal int critBonus;

	public override PrefixCategory Category => (PrefixCategory)5;

	public BardPrefix(float damageMult = 1f, float shootSpeedMult = 1f, float useTimeMult = 1f, int durationBonus = 0, int critBonus = 0)
	{
		this.damageMult = damageMult;
		this.shootSpeedMult = shootSpeedMult;
		this.useTimeMult = useTimeMult;
		this.durationBonus = durationBonus;
		this.critBonus = critBonus;
	}

	public override void Load()
	{
		if (BardPrefixes == null)
		{
			BardPrefixes = new List<int>();
		}
	}

	public override void Unload()
	{
		BardPrefixes = null;
	}

	public static bool DoConditionsApply(Item item)
	{
		if (item.ModItem is BardItem && item.maxStack == 1 && item.damage > 0)
		{
			return item.useStyle > 0;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		BardPrefixes.Add(((ModPrefix)this).Type);
	}

	public override void Apply(Item item)
	{
		if (item.ModItem is BardItem bardItem)
		{
			bardItem.DurationBonus = (short)(durationBonus * 60);
		}
	}

	public override void ModifyValue(ref float valueMult)
	{
		valueMult *= 1f + (float)durationBonus * 0.025f;
	}

	public override bool CanRoll(Item item)
	{
		return DoConditionsApply(item);
	}

	public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
	{
		damageMult = this.damageMult;
		shootSpeedMult = this.shootSpeedMult;
		useTimeMult = this.useTimeMult;
		critBonus = this.critBonus;
	}

	public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
	{
		if (durationBonus != 0)
		{
			bool bad = durationBonus < 0;
			yield return new TooltipLine(((ModType)this).Mod, "PrefixEmpowermentDuration", (bad ? "" : "+") + Engrossing.TooltipText.Format(new object[1] { durationBonus }))
			{
				IsModifier = true,
				IsModifierBad = bad
			};
		}
	}
}
