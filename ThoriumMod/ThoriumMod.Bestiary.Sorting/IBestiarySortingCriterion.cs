using System.Collections.Generic;
using Terraria;

namespace ThoriumMod.Bestiary.Sorting;

public interface IBestiarySortingCriterion
{
	/// <summary>
	/// Return true when correctly matched.
	/// </summary>
	bool FindMatch(KeyValuePair<int, NPC> match);

	/// <summary>
	/// Modify the list freely. Usually you want to do <paramref name="list" />.Remove(<paramref name="thisNPC" />) first.
	/// <br />It is important to re-add <paramref name="thisNPC" /> again, otherwise crashes happen.
	/// </summary>
	void ModifyList(List<KeyValuePair<int, NPC>> list, KeyValuePair<int, NPC> thisNPC, KeyValuePair<int, NPC> otherNPC);
}
