using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ParticleWhipPro : ModProjectile
{
	private readonly HashSet<int> hitTargets = new HashSet<int>();

	private readonly HashSet<int> foundTargets = new HashSet<int>();

	private UnifiedRandom rng;

	public override string Texture => "ThoriumMod/Empty";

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
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public bool HitFirstTarget
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = (value ? 1f : 0f);
		}
	}

	private bool NothingHitYet => hitTargets.Count == 0;

	public override void SetStaticDefaults()
	{
		Sets.NoLiquidDistortion[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.friendly = true;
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

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 6, 6, 173, 0f, 0f, 0, default(Color), 1.35f);
		Dust obj = Main.dust[num366];
		obj.velocity *= 0f;
		Main.dust[num366].noGravity = true;
		if (((ModProjectile)this).Projectile.HandleChaining(hitTargets, foundTargets, 10) || NothingHitYet)
		{
			return;
		}
		if (!HitFirstTarget)
		{
			HitFirstTarget = true;
			((ModProjectile)this).Projectile.timeLeft = 600;
		}
		WobbleTimer++;
		if (WobbleTimer > 2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -0.75f, 0.75f);
			((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -0.75f, 0.75f);
			WobbleTimer = 0;
		}
		float num477 = ((Entity)player).Center.X;
		float num478 = ((Entity)player).Center.Y;
		float num479 = 500f;
		bool flag17 = false;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false) && !hitTargets.Contains(((Entity)npc).whoAmI) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < num479 * num479 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
			{
				float num481 = ((Entity)npc).position.X + (float)(((Entity)npc).width / 2);
				float num482 = ((Entity)npc).position.Y + (float)(((Entity)npc).height / 2);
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
		if (!NothingHitYet)
		{
			return false;
		}
		return true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 0.75f);
			Main.dust[dust].noGravity = true;
		}
	}
}
