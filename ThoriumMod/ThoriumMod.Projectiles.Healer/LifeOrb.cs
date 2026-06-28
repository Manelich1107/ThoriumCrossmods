using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles.Healer;

public class LifeOrb : ModProjectile
{
	public int timer;

	public Vector2 rotVec = new Vector2(0f, 90f);

	public float rot;

	public int Index => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.timeLeft = 1200;
	}

	public override void AI()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		rot += 0.08f;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + Utils.RotatedBy(rotVec, (double)(rot + (float)Index * ((float)Math.PI * 2f / (float)player.ownedProjectileCounts[((ModProjectile)this).Projectile.type])), default(Vector2));
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if (timer >= 160)
		{
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
			((ModProjectile)this).Projectile.frame = 0;
			((ModProjectile)this).Projectile.penetrate = 3;
		}
		if (((ModProjectile)this).Projectile.frame == 0)
		{
			timer = 0;
			for (int num363 = 0; num363 < 3; num363++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<HarbingerDust>(), 0f, 0f, 150, default(Color), 1f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Dust obj = Main.dust[num366];
				obj.velocity *= 0f;
				Main.dust[num366].noGravity = true;
			}
		}
		else
		{
			timer++;
			for (int i = 0; i < 3; i++)
			{
				float num367 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float num368 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int num369 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<HarbingerDust>(), 0f, 0f, 150, default(Color), 0.2f);
				Main.dust[num369].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num367;
				Main.dust[num369].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num368;
				Dust obj2 = Main.dust[num369];
				obj2.velocity *= 0f;
				Main.dust[num369].noGravity = true;
			}
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && target != player && target.statLife < target.statLifeMax2 && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 900f && ((ModProjectile)this).Projectile.penetrate == 3)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((Entity)player).whoAmI, 6f, (float)((Entity)target).whoAmI, 0f);
				}
				((ModProjectile)this).Projectile.frame = 1;
				((ModProjectile)this).Projectile.penetrate = 1;
				break;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		for (int u = 0; u < 10; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<HarbingerDust>(), Utils.NextFloat(Main.rand, -7f, 7f), Utils.NextFloat(Main.rand, -7f, 7f), 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}
}
