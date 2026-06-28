using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Contracts;

public abstract class MonsterContract : ModType, ILocalizedModType, IModType
{
	public abstract List<int> RequiredMonsters { get; }

	public abstract ContractReward[] Rewards { get; }

	public virtual bool HasDescriptionCompleted => false;

	public virtual LocalizedText Title => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Title", (Func<string>)null);

	public virtual LocalizedText Description => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Description", (Func<string>)null);

	public virtual LocalizedText DescriptionCompleted => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "DescriptionCompleted", (Func<string>)null);

	/// <summary>
	/// This needs be ImmediateLoad because it's used for UIImage init
	/// </summary>
	public abstract Asset<Texture2D> Image { get; }

	public bool IsCompleted { get; internal set; }

	public ushort Id { get; internal set; }

	public string LocalizationCategory => "MonsterContracts";

	public Condition CompletedCondition => ThoriumConditions.CompletedMonsterContract(this);

	public virtual float Difficulty => 1f;

	public virtual bool CanModifyShop => true;

	public virtual ContractCriterion Criterion => ContractCriterion.None;

	public virtual bool CheckCompletion(NPC monster)
	{
		return RequiredMonsters.Contains(monster.netID);
	}

	public virtual void ModifyShop(NPCShop npcShop)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		ContractReward[] rewards = Rewards;
		for (int i = 0; i < rewards.Length; i++)
		{
			ContractReward reward = rewards[i];
			npcShop.Add(new Item(reward.Item, 1, 0)
			{
				shopCustomPrice = reward.Cost,
				shopSpecialCurrency = TrackerCustomCurrency.ID
			}, (Condition[])(object)new Condition[1] { CompletedCondition });
		}
	}

	protected override void Register()
	{
		ContractVault.AddContract(this);
	}

	public sealed override void SetupContent()
	{
		((ModType)this).SetStaticDefaults();
	}

	public bool IsAvailable()
	{
		if (Criterion.HasFlag(ContractCriterion.InHardmode) && !Main.hardMode)
		{
			return false;
		}
		if (Criterion.HasFlag(ContractCriterion.InPreHardmode) && Main.hardMode)
		{
			return false;
		}
		if (Criterion.HasFlag(ContractCriterion.AlmostAllKilled) && ContractVault.GetContracts().All((MonsterContract c) => c.IsCompleted || c.Criterion.HasFlag(ContractCriterion.InPreHardmode) || c.Criterion.HasFlag(ContractCriterion.AlmostAllKilled) || c.Criterion.HasFlag(ContractCriterion.LastContract)))
		{
			return false;
		}
		if (Criterion.HasFlag(ContractCriterion.LastContract) && !ContractVault.GetContracts().All((MonsterContract c) => c.IsCompleted || c.Criterion.HasFlag(ContractCriterion.InPreHardmode) || c.Criterion.HasFlag(ContractCriterion.AlmostAllKilled) || c.Criterion.HasFlag(ContractCriterion.LastContract)))
		{
			return false;
		}
		return true;
	}
}
