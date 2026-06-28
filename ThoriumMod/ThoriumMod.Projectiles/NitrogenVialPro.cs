using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class NitrogenVialPro : PlagueDoctorVialProjBase
{
	public override int ReactionID => 3;

	public override int ExplosionProj => ModContent.ProjectileType<BoomNitrogen>();
}
