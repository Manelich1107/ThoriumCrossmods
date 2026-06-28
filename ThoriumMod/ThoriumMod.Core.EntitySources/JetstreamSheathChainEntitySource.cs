using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Core.EntitySources;

public class JetstreamSheathChainEntitySource : EntitySource_OnHit
{
	public Vector2 Center { get; init; }

	public float Radius { get; init; }

	public int IgnoreWhoAmI { get; init; }

	public JetstreamSheathChainEntitySource(Entity attacker, Entity victim, Vector2 center, float radius, int ignoreWhoAmI, string context = null)
		: base(attacker, victim, context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Center = center;
		Radius = radius;
		IgnoreWhoAmI = ignoreWhoAmI;
	}
}
