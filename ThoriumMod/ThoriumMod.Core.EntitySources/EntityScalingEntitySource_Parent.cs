using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public class EntityScalingEntitySource_Parent : EntitySource_Parent, IEntitySource_HasScaling, IEntitySource
{
	public const float ScaleIncrease = 0.5f;

	public float Scale { get; init; }

	public EntityScalingEntitySource_Parent(Entity entity, float scaleIncrease = 0.5f, string context = null)
		: base(entity, context)
	{
		Scale = scaleIncrease;
	}
}
