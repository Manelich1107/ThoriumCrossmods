using Terraria;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class CandleCoveRain : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_239";

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(239);
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.tileCollide = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y <= ((Entity)((ModProjectile)this).Projectile).Center.Y + ((Entity)((ModProjectile)this).Projectile).velocity.Y;
	}
}
