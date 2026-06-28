using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public class TimeLeftEntitySource : EntitySource_Parent, IEntitySource_HasTimeLeft, IEntitySource
{
	public int TimeLeft { get; init; }

	public TimeLeftEntitySource(Entity entity, int timeLeft, string context = null)
		: base(entity, context)
	{
		TimeLeft = timeLeft;
	}
}
