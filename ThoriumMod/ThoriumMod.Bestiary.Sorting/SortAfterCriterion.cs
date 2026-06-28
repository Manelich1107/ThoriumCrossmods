using System.Collections.Generic;
using Terraria;

namespace ThoriumMod.Bestiary.Sorting;

/// <summary>
/// For now, choose a fixed otherNPC if you want to sort multiple NPCs after oneanother. A more elaborate implementation is TODO
/// </summary>
public class SortAfterCriterion : IBestiarySortingCriterion
{
	public int OtherNPC { get; init; }

	public SortAfterCriterion(int otherNPC)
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
		int insertIndex = list.IndexOf(otherNPC) + 1;
		list.Insert(insertIndex, thisNPC);
	}
}
