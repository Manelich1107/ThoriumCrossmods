using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Empowerments;

public sealed class EmpowermentGroup
{
	private readonly List<(byte type, byte level)> empowerments;

	public string Name { get; private set; }

	public Color? LineColor { get; private set; }

	public IList<(byte type, byte level)> Empowerments => empowerments.AsReadOnly();

	private EmpowermentGroup(string name, Color? lineColor, List<(byte type, byte level)> empowerments)
	{
		Name = name;
		LineColor = lineColor;
		this.empowerments = empowerments;
	}

	public static EmpowermentGroup NewGroup(List<(byte type, byte level)> empowerments, string name = "", Color? lineColor = null)
	{
		return new EmpowermentGroup(name, lineColor, empowerments);
	}

	public void AddInfo<T>(byte level) where T : Empowerment
	{
		empowerments.Add((EmpowermentLoader.EmpowermentType<T>(), level));
	}

	public void Sort(int itemType)
	{
		if (empowerments.Count > 1)
		{
			EmpowermentLoader.Sort(itemType, empowerments);
		}
	}

	public List<TooltipLine> GetTooltips(int index, bool showIcons = false)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		List<TooltipLine> tooltips = new List<TooltipLine>();
		if (!string.IsNullOrEmpty(Name))
		{
			if (empowerments.Count == 1)
			{
				tooltips.Add(new TooltipLine((Mod)(object)ThoriumMod.mod, "EmpowermentGroup" + index, Name + " - " + GetLine(empowerments[0], showIcons))
				{
					OverrideColor = LineColor
				});
			}
			else
			{
				tooltips.Add(new TooltipLine((Mod)(object)ThoriumMod.mod, "EmpowermentGroup" + index, Name + ":")
				{
					OverrideColor = LineColor
				});
				for (int i = 0; i < empowerments.Count; i++)
				{
					tooltips.Add(new TooltipLine((Mod)(object)ThoriumMod.mod, "Empowerment" + i, "- " + GetLine(empowerments[i], showIcons))
					{
						OverrideColor = LineColor
					});
				}
			}
		}
		else
		{
			for (int j = 0; j < empowerments.Count; j++)
			{
				tooltips.Add(new TooltipLine((Mod)(object)ThoriumMod.mod, "Empowerment" + j, GetLine(empowerments[j], showIcons)));
			}
		}
		return tooltips;
	}

	private string GetLine((byte type, byte level) emp, bool showIcons)
	{
		string text = EmpowermentLoader.EmpowermentNameLevelText.Format(new object[2]
		{
			EmpowermentLoader.GetDisplayName(emp.type),
			MiscHelper.TenToRoman(emp.level)
		});
		if (showIcons)
		{
			text = EmpowermentTagHandler.GenerateTag(emp.type) + " " + text;
		}
		return text;
	}
}
