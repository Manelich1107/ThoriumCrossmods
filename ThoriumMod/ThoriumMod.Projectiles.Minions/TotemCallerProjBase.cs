using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public abstract class TotemCallerProjBase : ModProjectile
{
	public virtual Vector3 LightColor => default(Vector3);

	public virtual float AttackDistance => 0f;

	public virtual int AttackCooldown => 0;

	public virtual int AnimationSpeed => 8;

	public int AttackTimer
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

	public sealed override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 48;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, LightColor);
		((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		AttackTimer++;
		int cd = AttackCooldown;
		float maxDistSQ = AttackDistance;
		if (cd > 0 && maxDistSQ > 0f && AttackTimer >= cd)
		{
			maxDistSQ *= maxDistSQ;
			AttackTimer = 0;
			((ModProjectile)this).Projectile.frameCounter = 0;
			int index = -1;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.CanBeChasedBy((object)null, false))
				{
					float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
					if (distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
					{
						maxDistSQ = distSQ;
						index = i;
					}
				}
			}
			if (index != -1)
			{
				Shoot(Main.npc[index]);
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > AnimationSpeed)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		SafeAI();
	}

	public virtual void SafeAI()
	{
	}

	/// <summary>
	/// Do an owner check when spawning projectiles
	/// </summary>
	public virtual void Shoot(NPC target)
	{
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
