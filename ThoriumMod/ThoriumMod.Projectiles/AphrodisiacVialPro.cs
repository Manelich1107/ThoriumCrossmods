using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class AphrodisiacVialPro : PlagueDoctorVialProjBase
{
	public override int ReactionID => 4;

	public override int ExplosionProj => ModContent.ProjectileType<BoomAphrodisiac>();
}
