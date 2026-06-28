using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;

namespace ThoriumMod.Core.ItemDropRules;

/// <summary>
/// Drops a set amount of items from the given options if rolled (rolls are not individual per option)
/// </summary>
public class MultipleFromRulesRule : IItemDropRule, INestedItemDropRule
{
	public IItemDropRule[] options;

	public int chanceDenominator;

	public int chanceNumerator;

	public int amount;

	public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

	public MultipleFromRulesRule(int amount, int chanceDenominator, params IItemDropRule[] options)
		: this(amount, chanceDenominator, 1, options)
	{
	}

	public MultipleFromRulesRule(int amount, int chanceDenominator = 1, int chanceNumerator = 1, params IItemDropRule[] options)
	{
		int len = options.Length;
		if (amount > len)
		{
			throw new ArgumentException($"{"amount"} ({amount}) is bigger than {"options"} length ({len})");
		}
		if (amount < 1)
		{
			throw new ArgumentException("amount cannot be less than 1");
		}
		this.amount = amount;
		this.chanceDenominator = chanceDenominator;
		this.chanceNumerator = chanceNumerator;
		this.options = options;
		ChainedRules = new List<IItemDropRuleChainAttempt>();
	}

	public bool CanDrop(DropAttemptInfo info)
	{
		return true;
	}

	public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return new ItemDropAttemptResult
		{
			State = (ItemDropAttemptResultState)3
		};
	}

	public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info, ItemDropRuleResolveAction resolveAction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (info.rng.Next(chanceDenominator) < chanceNumerator)
		{
			ItemDropAttemptResult result = new ItemDropAttemptResult
			{
				State = (ItemDropAttemptResultState)2
			};
			List<IItemDropRule> leftOptions = options.ToList();
			for (int i = 0; i < amount; i++)
			{
				IItemDropRule rule = Utils.Next<IItemDropRule>(info.rng, (IList<IItemDropRule>)leftOptions);
				resolveAction.Invoke(rule, info);
				leftOptions.Remove(rule);
			}
			return result;
		}
		return new ItemDropAttemptResult
		{
			State = (ItemDropAttemptResultState)1
		};
	}

	public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		float chance = (float)chanceNumerator / (float)chanceDenominator;
		float weightedChance = chance * ratesInfo.parentDroprateChance;
		float multiplier = 1f / (float)options.Length * weightedChance;
		multiplier *= (float)amount;
		for (int i = 0; i < options.Length; i++)
		{
			options[i].ReportDroprates(drops, ((DropRateInfoChainFeed)(ref ratesInfo)).With(multiplier));
		}
		Chains.ReportDroprates(ChainedRules, chance, drops, ratesInfo);
	}
}
