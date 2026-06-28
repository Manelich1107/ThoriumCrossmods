using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class MartyrEffect : OrbitingDustPro
{
	public override string Texture => "ThoriumMod/Empty";

	public override int Distance => 68;

	public override int RotatingCount => 25;

	public override int DustCount => 3;

	public override int DustType => 132;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 90;
	}

	public override void SafeAI(Entity target)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).Center.X > target.Center.X)
		{
			spoofedVelocity.X = 1f;
		}
		else
		{
			spoofedVelocity.X = -1f;
		}
		flyOut += 4;
	}
}
