using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class ArsenalStaffPro1 : ArsenalStaffProBase
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		maxEnemySearchDistance = 500f;
		maxRetreatDistance = 600f;
		maxRetreatDistanceTargeting = 1000f;
		maxIdleDistancePlayer = 150f;
		dashSpeed = 6f;
		idleOffset = new Vector2(-60f, -40f);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += (float)EmpowerCount * 0.15f;
	}

	public override void AI_IsAttacking(Player player)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.extraUpdates = EmpowerCount * 2;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
	}
}
