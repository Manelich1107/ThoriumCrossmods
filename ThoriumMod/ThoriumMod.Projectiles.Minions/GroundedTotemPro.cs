using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class GroundedTotemPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Sets.SentryShot[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 120;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int DustID = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height + 20, 1, ((Entity)target).velocity.X * 0.1f, -3f, 75, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
