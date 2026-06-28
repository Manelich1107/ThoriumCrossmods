using Terraria;

namespace ThoriumMod.Core.EntitySources;

public class HealOverTimeEntitySource : AttachedEntityEntitySource_Parent
{
	public int Duration { get; init; }

	public int HealInterval { get; init; }

	public HealOverTimeEntitySource(Entity entity, Entity attachedEntity, int duration, int healInterval, string context = null)
		: base(entity, attachedEntity, context)
	{
		Duration = duration;
		HealInterval = healInterval;
	}
}
