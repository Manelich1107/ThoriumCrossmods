using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class BoomAphrodisiac : PlagueDoctorVialExplosionProjBase
{
	public override int BuffType => ModContent.BuffType<Charmed>();

	public override void SafeSetStaticDefaults()
	{
	}
}
