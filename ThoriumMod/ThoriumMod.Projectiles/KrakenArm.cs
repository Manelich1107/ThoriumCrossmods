using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;

namespace ThoriumMod.Projectiles;

public class KrakenArm : TentacleArmBase
{
	public override int AttachedType => ModContent.NPCType<Kraken>();

	public override float MaxAngleSpeed => 0.01f;

	public override float MinLength => 86f;

	public override float MaxLength => 160f;
}
