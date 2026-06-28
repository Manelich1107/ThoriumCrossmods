using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public class DarkGateEntitySource : EntitySource_Parent
{
	public Vector2 Destination { get; init; }

	public int Heal { get; init; }

	public int Timer { get; init; }

	public DarkGateEntitySource(Entity entity, Vector2 destination, int heal, int timer, string context = null)
		: base(entity, context)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Destination = destination;
		Heal = heal;
		Timer = timer;
	}
}
