using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles.Minions;

public class LichSpectre2 : LichSpectre1
{
	public override int DustType => ModContent.DustType<HarbingerDust>();

	public override int ShootProj => ModContent.ProjectileType<LichSpectreBlast2>();
}
