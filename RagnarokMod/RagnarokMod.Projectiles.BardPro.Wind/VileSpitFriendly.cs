using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Enemy;

namespace RagnarokMod.Projectiles.BardPro.Wind;

public class VileSpitFriendly : VileSpit
{
	public override string Texture => "ThoriumMod/Projectiles/Enemy/VileSpit";

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).OnHitNPC(target, hit, damageDone);
		target.AddBuff(39, 120, false);
	}
}
