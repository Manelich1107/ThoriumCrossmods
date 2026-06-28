using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumRework.Projectiles;

public class KusarigamaOrb : HealingOrb
{
	public override Vector3 LightColor => new Vector3(0.05f, 0.05f, 0.05f);

	public override int HealAmountMax => 2;

	public override void SetDefaults()
	{
		((HealingOrb)this).SetDefaults();
		((ModProjectile)this).Projectile.alpha = 200;
	}

	public override void GetKillDustParams(out int type, out int alpha, out float scale)
	{
		type = 279;
		alpha = 200;
		scale = 0.75f;
	}
}
