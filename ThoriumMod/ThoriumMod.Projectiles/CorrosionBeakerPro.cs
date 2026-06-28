using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class CorrosionBeakerPro : PlagueDoctorVialProjBase
{
	public override int ReactionID => 2;

	public override int ExplosionProj => ModContent.ProjectileType<BoomCorrosive>();
}
