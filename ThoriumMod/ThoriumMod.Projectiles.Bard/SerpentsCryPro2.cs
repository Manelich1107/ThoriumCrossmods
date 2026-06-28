using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class SerpentsCryPro2 : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.extraUpdates = 4;
		((ModProjectile)this).AIType = 1;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 8;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity / 3f, 217, (Vector2?)Vector2.Zero, 200, default(Color), 1.35f).noGravity = true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 217, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 100, default(Color), 1.25f).noGravity = true;
		}
	}
}
