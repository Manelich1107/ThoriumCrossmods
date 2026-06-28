using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Scythe;

public class TerrariumHolyScythePro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 6;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<TerrariumBacklash>(), 120, false);
	}
}
