using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Minions;

public class ArsenalStaffPro2 : ArsenalStaffProBase
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		maxEnemySearchDistance = 700f;
		maxRetreatDistance = 800f;
		maxRetreatDistanceTargeting = 1200f;
		maxIdleDistancePlayer = 150f;
		dashSpeed = 5f;
		idleOffset = new Vector2(60f, -40f);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Stunned>(), 20 + 20 * EmpowerCount, false);
	}

	public override void AI_IsAttacking(Player player)
	{
		((ModProjectile)this).Projectile.extraUpdates = 1 + EmpowerCount;
	}
}
