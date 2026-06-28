using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PollenPikePro : ModProjectile
{
	public bool xStab;

	public bool yStab;

	public float rotateX;

	public float rotateXValue;

	public float rotateXShift;

	public float rotateY;

	public float rotateYValue;

	public float rotateYShift;

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = 19;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 49;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Main.player[((ModProjectile)this).Projectile.owner].AddBuff(48, 120, true, false);
	}
}
