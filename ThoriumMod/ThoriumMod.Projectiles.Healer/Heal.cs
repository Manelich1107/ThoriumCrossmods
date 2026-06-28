using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class Heal : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Player healedTarget = Main.player[(int)((ModProjectile)this).Projectile.ai[1]];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)healedTarget).Center;
		((ModProjectile)this).Projectile.ThoriumHeal((int)((ModProjectile)this).Projectile.ai[0], 30f, onHealEffects: true, bonusHealing: true, null, null, ((Entity)healedTarget).whoAmI);
	}
}
