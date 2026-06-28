using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Enemy;

public class SpectrumBall : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (value ? 1f : 0f);
		}
	}

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		if (Utils.NextBool(Main.rand, 4))
		{
			target.AddBuff(31, 120, false, false);
		}
		((ModProjectile)this).Projectile.Despawn();
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		if (!Spawned)
		{
			Spawned = true;
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		for (int num363 = 0; num363 < 3; num363++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 0, default(Color), 2f);
			Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
			Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
			Main.dust[num366].noGravity = true;
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
		}
		for (int i = 0; i < 2; i++)
		{
			float num3640 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
			float num3650 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
			int num3660 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 172, 0f, 0f, 0, default(Color), 2f);
			Main.dust[num3660].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num3640;
			Main.dust[num3660].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num3650;
			Main.dust[num3660].noGravity = true;
			Dust obj2 = Main.dust[num3660];
			obj2.velocity *= 0f;
		}
		float num3661 = ((Entity)((ModProjectile)this).Projectile).Center.X;
		float num3662 = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		float num3663 = 500f;
		bool flag17 = false;
		for (int j = 0; j < 255; j++)
		{
			Player player = Main.player[j];
			if (((Entity)player).active && !player.dead && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) < num3663 * num3663 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)player).Center, 1, 1))
			{
				float num3664 = ((Entity)player).Center.X;
				float num3665 = ((Entity)player).Center.Y;
				float num3666 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num3664) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num3665);
				if (num3666 < num3663)
				{
					num3663 = num3666;
					num3661 = num3664;
					num3662 = num3665;
					flag17 = true;
				}
			}
		}
		if (flag17)
		{
			float num3667 = 2f;
			Vector2 vector38 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num3668 = num3661 - vector38.X;
			float num3669 = num3662 - vector38.Y;
			float num3670 = (float)Math.Sqrt(num3668 * num3668 + num3669 * num3669);
			if (num3670 > 0f)
			{
				num3670 = num3667 / num3670;
			}
			num3668 *= num3670;
			num3669 *= num3670;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num3668) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num3669) / 21f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		for (int u = 0; u < 5; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 0.8f);
			Main.dust[dust].noGravity = true;
		}
		for (int l = 0; l < 5; l++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 172, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 0.8f);
			Main.dust[dust2].noGravity = true;
		}
	}
}
