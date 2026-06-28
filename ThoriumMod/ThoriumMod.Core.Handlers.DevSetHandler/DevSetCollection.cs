using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;

namespace ThoriumMod.Core.Handlers.DevSetHandler;

/// <summary>
/// Contains all items associated with a dev set, including some metadata
/// </summary>
public class DevSetCollection
{
	private readonly List<Condition> _conditions;

	/// <summary>
	/// The items associated with this dev set
	/// </summary>
	public List<int> Items { get; init; }

	/// <summary>
	/// If this should be separately rolled (additive drops, and separate from those with this not set, which choose 1 from all)
	/// </summary>
	public float? SeparateChance { get; init; }

	/// <summary>
	/// If the items from this dev set should only drop from boss bags not marked as <see cref="F:Terraria.ID.ItemID.Sets.PreHardmodeLikeBossBag" />
	/// </summary>
	public bool Hardmode { get; init; }

	public IReadOnlyList<Condition> Conditions => _conditions;

	public DevSetCollection(List<int> items, List<Condition> conditions, bool hardmode = false, float? separateChance = null)
	{
		Items = items.ToList();
		_conditions = conditions;
		Hardmode = hardmode;
		SeparateChance = separateChance;
	}

	public DevSetCollection(List<int> items, Condition condition = null, bool hardmode = false, float? separateChance = null)
		: this(items, (List<Condition>)null, hardmode, separateChance)
	{
		_conditions = new List<Condition>();
		if (condition != (Condition)null)
		{
			_conditions.Add(condition);
		}
	}

	public bool CanDrop(int bagType)
	{
		if ((!Hardmode || !Sets.PreHardmodeLikeBossBag[bagType]) && (!SeparateChance.HasValue || Utils.NextFloat(Main.rand) < SeparateChance.Value))
		{
			return Conditions.All((Condition c) => c.IsMet());
		}
		return false;
	}
}
