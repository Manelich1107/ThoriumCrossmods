using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles.Minions;

public class LichSpectreBlast2 : LichSpectreBlast1
{
	public override int DustType => ModContent.DustType<HarbingerDust>();
}
