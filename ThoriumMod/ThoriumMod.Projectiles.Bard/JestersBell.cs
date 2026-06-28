using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class JestersBell : BardProjectile
{
	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		fadeOutSpeed = 20;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.35f, 0.5f, 0.1f);
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - 17f;
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - 60f;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation -= 0.06f;
	}
}
