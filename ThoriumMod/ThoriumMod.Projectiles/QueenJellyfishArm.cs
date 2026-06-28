using Terraria.ModLoader;
using ThoriumMod.NPCs.BossQueenJellyfish;

namespace ThoriumMod.Projectiles;

public class QueenJellyfishArm : TentacleArmBase
{
	public override int AttachedType => ModContent.NPCType<QueenJellyfish>();

	public override float MaxAngleSpeed => 0.015f;

	public override float MinLength => 25f;

	public override float MaxLength => 250f;
}
