using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public interface IEntitySource_HasTimeLeft : IEntitySource
{
	int TimeLeft { get; }
}
