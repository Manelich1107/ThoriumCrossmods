using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace ThoriumMod.Empowerments;

public sealed class EmpowermentList : IEnumerable<EmpowermentGroup>, IEnumerable
{
	private List<EmpowermentGroup> groups;

	public int Count => groups.Count;

	public int ItemType { get; init; }

	public IList<(byte type, byte level)> this[int index] => groups[index].Empowerments;

	private EmpowermentList(int itemType)
	{
		ItemType = itemType;
		groups = new List<EmpowermentGroup>();
	}

	public static EmpowermentList CreateList(int itemType)
	{
		return new EmpowermentList(itemType);
	}

	public void AddGroup(string name = "", Color? lineColor = null, params (byte type, byte level)[] empowerments)
	{
		groups.Add(EmpowermentGroup.NewGroup(new List<(byte, byte)>(empowerments), name, lineColor));
	}

	/// <summary>
	/// Adds a single empowerment of Type "T" to a group at a specified index.
	/// </summary>
	/// <typeparam name="T">The Type of the empowerment to add.</typeparam>
	/// <param name="level">The level of the empowerment.</param>
	/// <param name="groupIndex">The index of the group to add this empowerment to. Defaults to 0.</param>
	public void AddInfo<T>(byte level, int groupIndex = 0) where T : Empowerment
	{
		if (groups.Count == groupIndex)
		{
			groups.Add(EmpowermentGroup.NewGroup(new List<(byte, byte)>()));
		}
		EmpowermentGroup empowermentGroup = groups[groupIndex];
		empowermentGroup.AddInfo<T>(level);
		empowermentGroup.Sort(ItemType);
	}

	public void ModifyTooltips(List<TooltipLine> tooltips, BardItemType itemType, bool showFull = true, bool showIcons = false, string keybind = "")
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		if (groups.Count == 0 || (groups.Count == 1 && groups[0].Empowerments.Count == 0))
		{
			return;
		}
		int index = tooltips.FindLastIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.StartsWith("Tooltip")) + 1;
		if (index == 0)
		{
			index = tooltips.FindIndex((TooltipLine tt) => (tt.Mod.Equals("Terraria") || tt.Mod.Equals("ThoriumMod")) && (tt.Name.StartsWith("Prefix") || tt.Name.Equals("Expert") || tt.Name.EndsWith("Price")));
			if (index == -1)
			{
				index = tooltips.Count;
			}
		}
		Color paleGreen = default(Color);
		((Color)(ref paleGreen))._002Ector(140, 250, 180);
		if (showFull)
		{
			if (itemType == BardItemType.Instrument)
			{
				tooltips.Insert(index++, new TooltipLine((Mod)(object)ThoriumMod.mod, "ItemTopTooltipText", ((object)EmpowermentLoader.ItemTopTooltipText).ToString())
				{
					OverrideColor = paleGreen
				});
			}
		}
		else
		{
			tooltips.Insert(index++, new TooltipLine((Mod)(object)ThoriumMod.mod, "ItemTopTooltipHoldShiftText", EmpowermentLoader.ItemTopTooltipHoldShiftText.Format(new object[1] { keybind }))
			{
				OverrideColor = paleGreen
			});
		}
		if (showFull)
		{
			for (int i = 0; i < groups.Count; i++)
			{
				tooltips.InsertRange(index, groups[i].GetTooltips(i, showIcons));
			}
		}
	}

	public IEnumerator<EmpowermentGroup> GetEnumerator()
	{
		return groups.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return groups.GetEnumerator();
	}
}
