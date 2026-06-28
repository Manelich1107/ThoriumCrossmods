using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class RadiantDamagePro : DummyDamage
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.timeLeft = 30;
	}
}
