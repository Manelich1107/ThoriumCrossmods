using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;

namespace ThoriumMod.Projectiles.Healer;

public class CurePro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public bool CureAllButSelf => ((ModProjectile)this).Projectile.ai[1] == 0f;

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
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int buffType = ModContent.BuffType<Cured>();
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 2500f)
			{
				if (CureAllButSelf && target != player)
				{
					target.AddBuff(buffType, 300, true, false);
				}
				else if (!CureAllButSelf)
				{
					target.AddBuff(buffType, 300, true, false);
				}
				break;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		if (CureAllButSelf)
		{
			for (int k = 0; k < 15; k++)
			{
				int num6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 65, 0f, 0f, 100, default(Color), 1.8f);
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
				int num9 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 74, 0f, 0f, 100, default(Color), 1.15f);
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
}
