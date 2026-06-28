using System.Collections.Generic;
using Terraria;

namespace ThoriumMod.Bestiary.Sorting;

/// <summary>
/// For now, choose a fixed otherNPC if you want to sort multiple NPCs before oneanother. A more elaborate implementation is TODO
/// </summary>
public class SortBeforeCriterion : IBestiarySortingCriterion
{
	public int OtherNPC { get; init; }

	public SortBeforeCriterion(int otherNPC)
	{
		OtherNPC = otherNPC;
	}

	public bool FindMatch(KeyValuePair<int, NPC> match)
	{
		return match.Key == OtherNPC;
	}

	public void ModifyList(List<KeyValuePair<int, NPC>> list, KeyValuePair<int, NPC> thisNPC, KeyValuePair<int, NPC> otherNPC)
	{
		list.Remove(thisNPC);
		int insertIndex = list.IndexOf(otherNPC);
		list.Insert(insertIndex, thisNPC);
	}
}
