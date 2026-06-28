using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PoseidonChargePro2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).AIType = 14;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void AI()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.01f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.01f, ModContent.ProjectileType<PoseidonChargePro3>(), (int)((double)((ModProjectile)this).Projectile.damage * 0.5), 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			((ModProjectile)this).Projectile.ai[1] = -5f;
		}
	}
}
