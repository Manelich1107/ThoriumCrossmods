using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class FieryTotemHostilePro : FieryTotemPro
{
	public override string Texture => "ThoriumMod/Projectiles/Minions/FieryTotemPro";

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(24, 90, false, false);
	}
}
