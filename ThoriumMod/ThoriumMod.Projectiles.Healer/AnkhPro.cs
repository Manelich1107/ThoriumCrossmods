using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;

namespace ThoriumMod.Projectiles.Healer;

public class AnkhPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
	}

	public override void AI()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (!((Entity)target).active || target == player || !(((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 3600f))
			{
				continue;
			}
			bool hasBuff = false;
			foreach (int buffType in ThoriumCacheHandler.PlayerDoTBuff.Concat(ThoriumCacheHandler.PlayerStatusBuff).Distinct())
			{
				if (target.HasBuff(buffType))
				{
					hasBuff = true;
					break;
				}
			}
			if (hasBuff)
			{
				target.AddBuff(ModContent.BuffType<Liberated>(), 180, true, false);
				break;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int num6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 32, 0f, 0f, 125, default(Color), 1.5f);
			Main.dust[num6].noGravity = true;
			Dust obj = Main.dust[num6];
			obj.velocity *= 0.75f;
			int num7 = Main.rand.Next(-50, 51);
			int num8 = Main.rand.Next(-50, 51);
			Main.dust[num6].position.X += num7;
			Main.dust[num6].position.Y += num8;
			Main.dust[num6].velocity.X = (0f - (float)num7) * 0.08f;
			Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.08f;
		}
		for (int i = 0; i < 15; i++)
		{
			int num9 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, 0f, 0f, 75, default(Color), 1.25f);
			Main.dust[num9].noGravity = true;
			Dust obj2 = Main.dust[num9];
			obj2.velocity *= 0.75f;
			int num10 = Main.rand.Next(-50, 51);
			int num11 = Main.rand.Next(-50, 51);
			Main.dust[num9].position.X += num10;
			Main.dust[num9].position.Y += num11;
			Main.dust[num9].velocity.X = (0f - (float)num10) * 0.08f;
			Main.dust[num9].velocity.Y = (0f - (float)num11) * 0.08f;
		}
	}
}
