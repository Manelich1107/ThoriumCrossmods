using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class BoomCombust : PlagueDoctorVialExplosionProjBase
{
	public override int BuffType => 24;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModProjectile)this).Projectile.scale = 1f;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		base.AI();
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.5f, 0.35f, 0.15f);
	}
}
