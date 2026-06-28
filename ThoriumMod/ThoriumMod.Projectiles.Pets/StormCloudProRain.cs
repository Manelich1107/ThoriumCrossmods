using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Pets;

public class StormCloudProRain : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.ignoreWater = true;
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.aiStyle = 45;
		((ModProjectile)this).AIType = 239;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (Collision.WetCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int x = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
		for (int j = 0; j < ((Entity)((ModProjectile)this).Projectile).height / 16 + 1; j++)
		{
			int y = (int)((Entity)((ModProjectile)this).Projectile).Top.Y / 16 + j;
			player.DoBootsEffect_PlaceFlowersOnTile(x, y);
		}
		return ((ModProjectile)this).OnTileCollide(oldVelocity);
	}

	public override bool PreKill(int timeLeft)
	{
		((ModProjectile)this).Projectile.type = ((ModProjectile)this).AIType;
		return ((ModProjectile)this).PreKill(timeLeft);
	}
}
