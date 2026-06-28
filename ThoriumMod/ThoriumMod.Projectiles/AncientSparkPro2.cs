using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using ThoriumMod.Buffs;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class AncientSparkPro2 : ModProjectile
{
	private readonly HashSet<int> hitTargets = new HashSet<int>();

	private readonly HashSet<int> foundTargets = new HashSet<int>();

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

	public int WobbleTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = (value ? 1f : 0f);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.NoLiquidDistortion[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 100;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (hitTargets.Contains(((Entity)target).whoAmI))
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (hit.Crit)
		{
			target.AddBuff(ModContent.BuffType<Paralyzed>(), 60, false);
			SoundEngine.PlaySound(ref ThoriumSounds.ParalyzeSound, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 15; i++)
			{
				int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 180, 0f, 0f, 100, default(Color), 1.25f);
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
		}
	}

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override void AI()
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.HandleChaining(hitTargets, foundTargets, 4))
		{
			return;
		}
		if (!Spawned)
		{
			Spawned = true;
			for (int k = 0; k < 5; k++)
			{
				int num367 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 180, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.25f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.25f, 125, default(Color), 1.25f);
				Main.dust[num367].noGravity = true;
			}
			for (int u = 0; u < 15; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 180, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.35f);
				Main.dust[dust].noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item15, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		int num368 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 180, 0f, 0f, 75, default(Color), 1.25f);
		Main.dust[num368].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X;
		Main.dust[num368].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		Dust obj2 = Main.dust[num368];
		obj2.velocity *= 0f;
		Main.dust[num368].noGravity = true;
		WobbleTimer++;
		if (WobbleTimer > 2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -0.75f, 0.75f);
			((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -0.75f, 0.75f);
			WobbleTimer = 0;
		}
		float num477 = ((Entity)obj).Center.X;
		float num478 = ((Entity)obj).Center.Y;
		float num479 = 650f;
		bool flag17 = false;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false) && !hitTargets.Contains(((Entity)npc).whoAmI) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < num479 * num479 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
			{
				float num481 = ((Entity)npc).Center.X;
				float num482 = ((Entity)npc).Center.Y;
				float num483 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num482);
				if (num483 < num479)
				{
					num479 = num483;
					num477 = num481;
					num478 = num482;
					flag17 = true;
				}
			}
		}
		if (flag17)
		{
			float num488 = 2.5f;
			Vector2 vector38 = default(Vector2);
			((Vector2)(ref vector38))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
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
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 180, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1.15f).noGravity = true;
		}
	}
}
