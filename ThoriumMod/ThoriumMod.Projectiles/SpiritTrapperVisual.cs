using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SpiritTrapperVisual : OrbitingDustPro
{
	public override string Texture => "ThoriumMod/Empty";

	public override int Distance => 60;

	public override int RotatingCount => 5;

	public override float Rotation => 0.2f;

	public override int DustCount => 3;

	public override int DustType => 113;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.timeLeft = 30;
	}

	public override void SafeAI(Entity target)
	{
		if (flyOut > -60)
		{
			flyOut -= 4;
		}
	}

	public override void ModifyDust(Dust dust)
	{
		base.ModifyDust(dust);
		dust.noLight = false;
	}
}
