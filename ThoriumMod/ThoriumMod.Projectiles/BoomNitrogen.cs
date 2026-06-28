using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class BoomNitrogen : PlagueDoctorVialExplosionProjBase
{
	public override int BuffType => ModContent.BuffType<Freezing>();

	public override void SafeSetStaticDefaults()
	{
	}
}
