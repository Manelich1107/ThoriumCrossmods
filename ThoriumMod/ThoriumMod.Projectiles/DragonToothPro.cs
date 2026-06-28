using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class DragonToothPro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 6;
		((Entity)((ModProjectile)this).Projectile).height = 6;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 70;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(39, 180, false);
	}

	public override void AI()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 70)
		{
			((ModProjectile)this).Projectile.timeLeft = 70;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 7f)
		{
			float num297 = 1f;
			if (((ModProjectile)this).Projectile.ai[0] == 8f)
			{
				num297 = 0.25f;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 9f)
			{
				num297 = 0.5f;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 10f)
			{
				num297 = 0.75f;
			}
			((ModProjectile)this).Projectile.ai[0] += 1f;
			int num298 = 75;
			if (num298 == 6 || Utils.NextBool(Main.rand, 2))
			{
				for (int i = 0; i < 1; i++)
				{
					int num300 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, num298, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.2f);
					if (!Utils.NextBool(Main.rand, 3) || (num298 == 75 && Utils.NextBool(Main.rand, 3)))
					{
						Main.dust[num300].noGravity = true;
						Dust obj = Main.dust[num300];
						obj.scale *= 3f;
						Dust dust52 = Main.dust[num300];
						dust52.velocity.X = dust52.velocity.X * 2f;
						Dust dust53 = Main.dust[num300];
						dust53.velocity.Y = dust53.velocity.Y * 2f;
					}
					else
					{
						Dust obj2 = Main.dust[num300];
						obj2.scale *= 1.5f;
					}
					Dust dust54 = Main.dust[num300];
					dust54.velocity.X = dust54.velocity.X * 1.2f;
					Dust dust55 = Main.dust[num300];
					dust55.velocity.Y = dust55.velocity.Y * 1.2f;
					Dust obj3 = Main.dust[num300];
					obj3.scale *= num297;
					if (num298 == 75)
					{
						Dust obj4 = Main.dust[num300];
						obj4.velocity += ((Entity)((ModProjectile)this).Projectile).velocity;
						if (!Main.dust[num300].noGravity)
						{
							Dust obj5 = Main.dust[num300];
							obj5.velocity *= 0.5f;
						}
					}
				}
			}
		}
		else
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.3f * (float)((Entity)((ModProjectile)this).Projectile).direction;
	}
}
