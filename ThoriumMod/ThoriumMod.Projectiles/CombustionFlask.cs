using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class CombustionFlask : PlagueDoctorVialProjBase
{
	public override int ReactionID => 1;

	public override int ExplosionProj => ModContent.ProjectileType<BoomCombust>();
}
