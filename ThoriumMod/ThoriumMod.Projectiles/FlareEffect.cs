using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class FlareEffect : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 15;
	}

	public override void AI()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.Y += ((ModProjectile)this).Projectile.ai[0];
		if (Utils.NextBool(Main.rand, 2))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height + 5, 57, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.4f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
