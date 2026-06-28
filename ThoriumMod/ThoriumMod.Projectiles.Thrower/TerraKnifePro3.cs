using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace ThoriumMod.Projectiles.Thrower;

public class TerraKnifePro3 : ModProjectile
{
	private UnifiedRandom rng;

	public UnifiedRandom Rng
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (rng == null)
			{
				rng = new UnifiedRandom(RandomSeed / (1 + ((ModProjectile)this).Projectile.identity));
			}
			return rng;
		}
	}

	public int RandomSeed
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public int TargetIndex => (int)((ModProjectile)this).Projectile.ai[1];

	public int WobbleTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 6; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 107, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 175, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override void AI()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		WobbleTimer++;
		if (WobbleTimer > 2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -1f, 1f);
			((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -1f, 1f);
			WobbleTimer = 0;
		}
		int index = TargetIndex;
		if (index < 0 || index >= Main.maxNPCs)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		NPC target = Main.npc[index];
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 100f)
		{
			((ModProjectile)this).Projectile.friendly = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft >= 300)
		{
			return;
		}
		float num477 = ((Entity)((ModProjectile)this).Projectile).Center.X;
		float num478 = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		float num479 = 1500f;
		bool flag17 = false;
		if (target.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < num479 * num479)
		{
			float num481 = ((Entity)target).position.X + (float)(((Entity)target).width / 2);
			float num482 = ((Entity)target).position.Y + (float)(((Entity)target).height / 2);
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num482) < num479)
			{
				num477 = num481;
				num478 = num482;
				flag17 = true;
			}
		}
		if (flag17)
		{
			float num488 = 10f;
			Vector2 vector38 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num489 = num477 - vector38.X;
			float num490 = num478 - vector38.Y;
			float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
			if (num491 > 0f)
			{
				num491 = num488 / num491;
			}
			num489 *= num491;
			num490 *= num491;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num489) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num490) / 21f;
			for (int i = 0; i < 2; i++)
			{
				float num492 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float num493 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int num494 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 107, 0f, 0f, 150, default(Color), 1.15f);
				Main.dust[num494].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num492;
				Main.dust[num494].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num493;
				Dust obj = Main.dust[num494];
				obj.velocity *= 0f;
				Main.dust[num494].noGravity = true;
			}
		}
	}
}
