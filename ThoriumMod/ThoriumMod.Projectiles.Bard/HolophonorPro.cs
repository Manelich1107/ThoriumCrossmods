using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class HolophonorPro : BardProjectile
{
	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 82;
		((Entity)((ModProjectile)this).Projectile).height = 82;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 1200;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.85f * (0.1f * (float)((ModProjectile)this).Projectile.timeLeft);
	}

	public override void AI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] < 2f)
		{
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 159, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.2f).noGravity = true;
			}
			((ModProjectile)this).Projectile.localAI[0] += 1f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.02f;
	}
}
