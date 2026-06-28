using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public class TentacleEntitySource : EntitySource_Parent
{
	public int Index { get; init; }

	public TentacleEntitySource(Entity entity, int index, string context = null)
		: base(entity, context)
	{
		Index = index;
	}
}
