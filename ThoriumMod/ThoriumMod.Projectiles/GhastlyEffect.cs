using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GhastlyEffect : OrbitingDustPro
{
	public override string Texture => "ThoriumMod/Empty";

	public override int RotatingCount => 20;

	public override int DustCount => 2;

	public override int DustType => 15;

	public override float Rotation => -0.1f;

	public override bool RotationAffectedByDirection => false;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override void SafeAI(Entity target)
	{
		if (flyOut < 50)
		{
			flyOut += 4;
		}
	}

	public override void ModifyDust(Dust dust)
	{
		dust.noLight = false;
		dust.scale = 1.2f;
		dust.alpha = 200;
	}
}
