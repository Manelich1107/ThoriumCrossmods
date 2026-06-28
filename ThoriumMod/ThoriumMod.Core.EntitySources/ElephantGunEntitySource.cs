using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public class ElephantGunEntitySource : EntitySource_ItemUse_WithAmmo, IEntitySource_HasScaling, IEntitySource
{
	public const float ScaleIncrease = 0.25f;

	public float Scale { get; init; }

	public ElephantGunEntitySource(Player player, Item item, int ammoItemIdUsed, float scaleIncrease = 0.25f, string context = null)
		: base(player, item, ammoItemIdUsed, context)
	{
		Scale = scaleIncrease;
	}

	public ElephantGunEntitySource(EntitySource_ItemUse_WithAmmo source, float scaleIncrease = 0.25f, string context = null)
		: this(((EntitySource_ItemUse)source).Player, ((EntitySource_ItemUse)source).Item, source.AmmoItemIdUsed, scaleIncrease, context)
	{
	}
}
