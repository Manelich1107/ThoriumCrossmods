using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class WhisperingTentacle2 : WhisperingTentacle
{
	public override int FrameSpeed => 6;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).DrawOriginOffsetY = 4;
	}
}
