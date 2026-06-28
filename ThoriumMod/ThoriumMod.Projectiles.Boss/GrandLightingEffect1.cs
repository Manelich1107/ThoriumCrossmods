using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class GrandLightingEffect1 : OrbitingDustPro
{
	public bool pulse;

	public override string Texture => "ThoriumMod/Empty";

	public override int Distance => 80;

	public override int RotatingCount => 6;

	public override float Rotation => 0.1f;

	public override int DustCount => 2;

	public override int DustType => 15;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void SafeAI(Entity target)
	{
		if (flyOut < 20 && !pulse)
		{
			flyOut += 2;
		}
		else
		{
			flyOut -= 2;
		}
		if (flyOut == 20)
		{
			pulse = true;
		}
	}

	public override void ModifyDust(Dust dust)
	{
		base.ModifyDust(dust);
		dust.alpha = 125;
		dust.scale = 1.25f;
		dust.noLight = false;
	}
}
