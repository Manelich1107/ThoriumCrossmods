using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class PortableWintergatanPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = 14;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 8;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).AIType = 24;
		fadeOutTime = 20;
		fadeOutSpeed = 10;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
