using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles.Healer;

public class HealingOrbTeal : HealingOrb
{
	public override Vector3 LightColor => new Vector3(0.1f, 0.35f, 0.25f);

	public override void GetKillDustParams(out int type, out int alpha, out float scale)
	{
		type = ModContent.DustType<HarbingerDust>();
		alpha = 150;
		scale = 0.75f;
	}
}
