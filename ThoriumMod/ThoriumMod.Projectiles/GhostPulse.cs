using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GhostPulse : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 80;
		((ModProjectile)this).Projectile.extraUpdates = 100;
		((ModProjectile)this).AIType = 294;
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
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		for (int num454 = 0; num454 < 4; num454++)
		{
			Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
			vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num454 * 0.25f);
			((ModProjectile)this).Projectile.alpha = 50;
			int num455 = Dust.NewDust(vector36, 1, 1, 172, 0f, 0f, 0, default(Color), 0.8f);
			Main.dust[num455].noGravity = true;
			Main.dust[num455].position = vector36;
			Main.dust[num455].scale = (float)Main.rand.Next(75, 100) * 0.01f;
			Dust obj = Main.dust[num455];
			obj.velocity *= 0.2f;
		}
	}
}
