using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class BlackLotusPro2 : HomingLotusPro
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool HomingOnPlayer => false;

	public override bool NPCCanBeHomedInOn(NPC npc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (base.NPCCanBeHomedInOn(npc))
		{
			return Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1);
		}
		return false;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.friendly = true;
		base.SetDefaults();
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(153, 30, false);
	}
}
