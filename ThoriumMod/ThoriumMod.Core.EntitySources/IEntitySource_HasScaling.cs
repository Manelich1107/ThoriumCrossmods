using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public interface IEntitySource_HasScaling : IEntitySource
{
	float Scale { get; }
}
