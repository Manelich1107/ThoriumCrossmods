using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class TheWhirlpoolPro : ModProjectile
{
	public int timer;

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(547);
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.scale = 1f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 172, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 125, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override bool PreAI()
	{
		ProjectileExtras.YoyoAI(((Entity)((ModProjectile)this).Projectile).whoAmI, 30f, 350f, 16f, 0.35f, delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 172, 0f, 0f, 100, default(Color), 1.15f);
			Main.dust[num].noGravity = true;
			Dust obj = Main.dust[num];
			obj.velocity *= 0.75f;
			int num2 = Main.rand.Next(-55, 56);
			int num3 = Main.rand.Next(-55, 56);
			Main.dust[num].position.X += num2;
			Main.dust[num].position.Y += num3;
			Main.dust[num].velocity.X = (0f - (float)num2) * 0.075f;
			Main.dust[num].velocity.Y = (0f - (float)num3) * 0.075f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC val = Main.npc[i];
				if (val.CanBeChasedBy((object)null, false) && val.CanBeMoved() && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)val).Center) < 10000f)
				{
					float num4 = 10f;
					Vector2 center = ((Entity)val).Center;
					float num5 = ((Entity)((ModProjectile)this).Projectile).Center.X - center.X;
					float num6 = ((Entity)((ModProjectile)this).Projectile).Center.Y - center.Y;
					float num7 = (float)Math.Sqrt(num5 * num5 + num6 * num6);
					if (num7 > 0f)
					{
						num7 = num4 / num7;
					}
					num5 *= num7;
					num6 *= num7;
					int num8 = 5;
					((Entity)val).velocity.X = (((Entity)val).velocity.X * (float)(num8 - 1) + num5) / (float)num8;
					((Entity)val).velocity.Y = (((Entity)val).velocity.Y * (float)(num8 - 1) + num6) / (float)num8;
				}
			}
		});
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawString(((Entity)((ModProjectile)this).Projectile).whoAmI);
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
