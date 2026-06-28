using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public interface IEntitySource_HasAttachedEntity : IEntitySource
{
	Entity AttachedEntity { get; }
}
