using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class BoomCorrosive : PlagueDoctorVialExplosionProjBase
{
	public override int BuffType => ModContent.BuffType<Corrosion>();

	public override void SafeSetStaticDefaults()
	{
	}
}
