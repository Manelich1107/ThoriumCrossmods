using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Enemy;

public class CorpseBloomBite : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(20, 600, true, false);
		}
		for (int k = 0; k < 8; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)target).position.X, ((Entity)target).position.Y + 2f), ((Entity)target).width, ((Entity)target).height, 39, ((Entity)target).velocity.X * 0.2f, ((Entity)target).velocity.Y * 0.2f, 100, default(Color), 1.2f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
