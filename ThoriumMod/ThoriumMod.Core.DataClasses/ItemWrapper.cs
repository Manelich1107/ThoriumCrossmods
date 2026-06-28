using System.Diagnostics.CodeAnalysis;
using Terraria;

namespace ThoriumMod.Core.DataClasses;

/// <summary>
/// Contains an Item instance, used for cleaner code regarding projectile sources.
/// </summary>
public struct ItemWrapper
{
	public Item Item { get; private set; }

	public bool Active
	{
		get
		{
			if (Item != null)
			{
				return !Item.IsAir;
			}
			return false;
		}
	}

	public void Reset()
	{
		Item = null;
	}

	public void Set([NotNull] Item item)
	{
		Item = item;
	}
}
