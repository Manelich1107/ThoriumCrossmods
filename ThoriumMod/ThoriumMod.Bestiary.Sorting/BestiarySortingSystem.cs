using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Bestiary.Sorting;

public class BestiarySortingSystem : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_GetSortedBestiaryEntriesList _003C0_003E__BestiaryHelper_GetSortedBestiaryEntriesList;
	}

	private static Dictionary<int, IBestiarySortingCriterion> SortingCriteriaByNPC { get; set; }

	public static void SetCriterion(int type, IBestiarySortingCriterion criterion)
	{
		SortingCriteriaByNPC[type] = criterion;
	}

	public override void Load()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SortingCriteriaByNPC = new Dictionary<int, IBestiarySortingCriterion>();
		object obj = _003C_003EO._003C0_003E__BestiaryHelper_GetSortedBestiaryEntriesList;
		if (obj == null)
		{
			hook_GetSortedBestiaryEntriesList val = BestiaryHelper_GetSortedBestiaryEntriesList;
			_003C_003EO._003C0_003E__BestiaryHelper_GetSortedBestiaryEntriesList = val;
			obj = (object)val;
		}
		BestiaryHelper.GetSortedBestiaryEntriesList += (hook_GetSortedBestiaryEntriesList)obj;
	}

	public override void Unload()
	{
		SortingCriteriaByNPC = null;
	}

	private static List<KeyValuePair<int, NPC>> BestiaryHelper_GetSortedBestiaryEntriesList(orig_GetSortedBestiaryEntriesList orig, BestiaryDatabase database)
	{
		List<KeyValuePair<int, NPC>> list = orig.Invoke(database);
		ModifyList(list);
		return list;
	}

	private static void ModifyList(List<KeyValuePair<int, NPC>> list)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		KeyValuePair<int, NPC> defaultEntry = default(KeyValuePair<int, NPC>);
		int iterations = 5;
		for (int i = 0; i < iterations; i++)
		{
			foreach (KeyValuePair<int, IBestiarySortingCriterion> pair in SortingCriteriaByNPC)
			{
				int type = pair.Key;
				IBestiarySortingCriterion criterion = pair.Value;
				KeyValuePair<int, NPC> thisNPC = list.FirstOrDefault((KeyValuePair<int, NPC> x) => x.Key == type);
				if (thisNPC.Equals(defaultEntry) && (!Sets.NPCBestiaryDrawOffset.TryGetValue(type, out var modifier) || !modifier.Hide))
				{
					throw new Exception($"{thisNPC.Value} tries to sort itself while not being in the bestiary in the first place!");
				}
				KeyValuePair<int, NPC> otherNPC = list.FirstOrDefault((KeyValuePair<int, NPC> x) => criterion.FindMatch(x));
				if (otherNPC.Equals(defaultEntry))
				{
					throw new Exception($"{thisNPC.Value} tries to sort to something that is not in the bestiary!");
				}
				if (thisNPC.Equals(otherNPC))
				{
					throw new Exception($"{thisNPC.Value} cannot be sorted to itself!");
				}
				criterion.ModifyList(list, thisNPC, otherNPC);
			}
		}
	}
}
