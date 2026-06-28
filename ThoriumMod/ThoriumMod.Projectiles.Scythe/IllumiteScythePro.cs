using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Scythe;

public class IllumiteScythePro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		dustCount = 2;
		dustType = 205;
		dustOffset = new Vector2(-20f, 12f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.2f;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<IlluminatedNPC>(), 180, false);
	}
}
