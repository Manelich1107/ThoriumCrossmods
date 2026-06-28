using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class ShieldDroneLaser : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 4;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 176;
		((ModProjectile)this).Projectile.extraUpdates = 25;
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
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		for (int num452 = 0; num452 < 4; num452++)
		{
			Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
			vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num452 * 0.25f);
			int num453 = Dust.NewDust(vector36, 1, 1, 229, 0f, 0f, 0, default(Color), 0.8f);
			Main.dust[num453].noGravity = true;
			Main.dust[num453].position = vector36;
			Main.dust[num453].scale = (float)Main.rand.Next(75, 100) * 0.012f;
			Dust obj = Main.dust[num453];
			obj.velocity *= 0.2f;
		}
		for (int i = 0; i < 2; i++)
		{
			Vector2 vector37 = ((Entity)((ModProjectile)this).Projectile).position;
			vector37 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)i * 0.25f);
			int num455 = Dust.NewDust(vector37, 1, 1, 15, 0f, 0f, 0, default(Color), 0.8f);
			Main.dust[num455].noGravity = true;
			Main.dust[num455].position = vector37;
			Main.dust[num455].scale = (float)Main.rand.Next(75, 100) * 0.016f;
			Dust obj2 = Main.dust[num455];
			obj2.velocity *= 0.2f;
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && target != player && ((ModProjectile)this).Projectile.penetrate != 1 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 900f)
			{
				int healAmount = Math.Min(ShieldDroneBeacon.ShieldMax, player.GetThoriumPlayer().healBonus);
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealerShieldNoSelf>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)healAmount, (float)ShieldDroneBeacon.ShieldTotal, 0f);
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.penetrate--;
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				break;
			}
		}
	}
}
