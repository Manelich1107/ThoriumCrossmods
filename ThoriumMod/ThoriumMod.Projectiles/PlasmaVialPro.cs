using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PlasmaVialPro : PlagueDoctorVialProjBase
{
	public override int ReactionID => 5;

	public override int ExplosionProj => ModContent.ProjectileType<BoomPlasma>();
}
