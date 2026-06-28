using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Contracts;

public class ContractVault : ModSystem
{
	public const ushort MaxContracts = ushort.MaxValue;

	private static readonly Lazy<List<MonsterContract>> ContractsLazy = new Lazy<List<MonsterContract>>(() => new List<MonsterContract>());

	private static List<MonsterContract> Contracts => ContractsLazy.Value;

	private static Dictionary<ushort, LocalizedText> ContractTitles { get; set; }

	private static Dictionary<ushort, LocalizedText> ContractDescriptions { get; set; }

	private static Dictionary<ushort, LocalizedText> ContractDescriptionsCompleted { get; set; }

	public static int Count => Contracts.Count;

	public static int AvailableCount => AvailableContracts.Count();

	public static int CompletedCount => CompletedContracts.Count();

	public static IEnumerable<MonsterContract> CompletedContracts => Contracts.Where((MonsterContract c) => c.IsCompleted);

	public static IEnumerable<MonsterContract> AvailableContracts => Contracts.Where((MonsterContract c) => c.IsAvailable());

	public override void OnModLoad()
	{
		ContractTitles = new Dictionary<ushort, LocalizedText>();
		ContractDescriptions = new Dictionary<ushort, LocalizedText>();
		ContractDescriptionsCompleted = new Dictionary<ushort, LocalizedText>();
	}

	public override void OnModUnload()
	{
		Contracts.Clear();
		ContractTitles.Clear();
		ContractDescriptions.Clear();
		ContractDescriptionsCompleted.Clear();
	}

	public override void PostSetupRecipes()
	{
		foreach (MonsterContract contract in Contracts)
		{
			ContractTitles[contract.Id] = contract.Title;
			ContractDescriptions[contract.Id] = contract.Description;
			if (contract.HasDescriptionCompleted)
			{
				ContractDescriptionsCompleted[contract.Id] = contract.DescriptionCompleted;
			}
		}
	}

	public static ReadOnlyCollection<MonsterContract> GetContracts()
	{
		return Contracts.AsReadOnly();
	}

	internal static void AddContract(MonsterContract contract)
	{
		ushort count = (ushort)Count;
		if (count == ushort.MaxValue)
		{
			throw new Exception($"Maximum number of contracts reached ({ushort.MaxValue})!");
		}
		contract.Id = count;
		ModTypeLookup<MonsterContract>.Register(contract);
		Contracts.Add(contract);
	}

	public static void ResetContracts()
	{
		foreach (MonsterContract contract in Contracts)
		{
			contract.IsCompleted = false;
		}
	}

	public static T GetContract<T>() where T : MonsterContract
	{
		return (T)Contracts.FirstOrDefault((MonsterContract c) => ((object)c).GetType() == typeof(T));
	}

	public static MonsterContract GetContract(ushort id)
	{
		return Contracts.FirstOrDefault((MonsterContract c) => c.Id == id);
	}

	public static LocalizedText GetContractTitle(MonsterContract contract)
	{
		return ContractTitles[contract.Id];
	}

	public static LocalizedText GetContractDescription(MonsterContract contract)
	{
		return ((contract.HasDescriptionCompleted && contract.IsCompleted) ? ContractDescriptionsCompleted : ContractDescriptions)[contract.Id];
	}
}
