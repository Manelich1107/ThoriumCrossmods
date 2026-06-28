using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class MaestroSetPro1 : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 6;
		((Entity)((ModProjectile)this).Projectile).height = 6;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 50;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void AI()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		for (int num451 = 0; num451 < 2; num451++)
		{
			Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
			vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num451 * 0.25f);
			int num452 = Dust.NewDust(vector36, 1, 1, 91, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num452].noGravity = true;
			Main.dust[num452].position = vector36;
			Dust obj = Main.dust[num452];
			obj.velocity *= 0.2f;
		}
	}
}
