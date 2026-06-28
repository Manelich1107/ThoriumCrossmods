using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public class AttachedEntityEntitySource_Parent : EntitySource_Parent, IEntitySource_HasAttachedEntity, IEntitySource
{
	public Entity AttachedEntity { get; init; }

	public AttachedEntityEntitySource_Parent(Entity entity, Entity attachedEntity, string context = null)
		: base(entity, context)
	{
		AttachedEntity = attachedEntity;
	}
}
