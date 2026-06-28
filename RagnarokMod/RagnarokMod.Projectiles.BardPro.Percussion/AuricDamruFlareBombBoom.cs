using CalamityMod.Buffs.DamageOverTime;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class AuricDamruFlareBombBoom : BardProjectile
{
	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 150;
		((Entity)((ModProjectile)this).Projectile).height = 150;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 1;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.scale = 2f;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Dragonfire>(), 180, false);
	}
}
