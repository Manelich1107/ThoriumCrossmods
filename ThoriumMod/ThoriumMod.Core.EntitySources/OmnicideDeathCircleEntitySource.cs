using Terraria;

namespace ThoriumMod.Core.EntitySources;

public class OmnicideDeathCircleEntitySource : AttachedEntityEntitySource_Parent
{
	public bool CounterClockWise { get; init; }

	public int Index { get; init; }

	public OmnicideDeathCircleEntitySource(Entity entity, Entity attachedEntity, bool counterClockWise, int index, string context = null)
		: base(entity, attachedEntity, context)
	{
		CounterClockWise = counterClockWise;
		Index = index;
	}
}
