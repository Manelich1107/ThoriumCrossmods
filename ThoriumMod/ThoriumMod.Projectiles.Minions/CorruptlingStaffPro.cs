using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class CorruptlingStaffPro : ModProjectile
{
	public bool justSummoned = true;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(388);
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = 66;
		((ModProjectile)this).Projectile.scale = 1.1f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).AIType = 388;
		((ModProjectile)this).DrawOffsetX = -8;
		((ModProjectile)this).DrawOriginOffsetX = 0f;
		((ModProjectile)this).DrawOriginOffsetY = -4;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(20, 180, false);
	}

	public override void AI()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.FixProjectileOverlap(1f, 0.04f);
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.minionCorruptlingStaff = false;
		}
		if (modPlayer.minionCorruptlingStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		else if (!justSummoned && ((ModProjectile)this).Projectile.timeLeft <= 2)
		{
			((ModProjectile)this).AIType = -1;
		}
		justSummoned = false;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override bool MinionContactDamage()
	{
		return ((ModProjectile)this).Projectile.ai[0] == 2f;
	}
}
