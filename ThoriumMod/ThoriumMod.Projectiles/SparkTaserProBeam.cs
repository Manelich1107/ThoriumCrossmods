using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SparkTaserProBeam : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 78)
		{
			for (int num452 = 0; num452 < 4; num452++)
			{
				Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
				vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num452 * 0.25f);
				int num453 = Dust.NewDust(vector36, 1, 1, 60, 0f, 0f, 0, default(Color), 0.8f);
				Main.dust[num453].noGravity = true;
				Main.dust[num453].position = vector36;
				Main.dust[num453].scale = (float)Main.rand.Next(75, 100) * 0.015f;
				Dust obj = Main.dust[num453];
				obj.velocity *= 0.2f;
			}
			for (int i = 0; i < 4; i++)
			{
				Vector2 vector37 = ((Entity)((ModProjectile)this).Projectile).position;
				vector37 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)i * 0.25f);
				int num455 = Dust.NewDust(vector37, 1, 1, 90, 0f, 0f, 0, default(Color), 0.8f);
				Main.dust[num455].noGravity = true;
				Main.dust[num455].position = vector37;
				Main.dust[num455].scale = (float)Main.rand.Next(75, 100) * 0.01f;
				Dust obj2 = Main.dust[num455];
				obj2.velocity *= 0.2f;
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
		return true;
	}
}
