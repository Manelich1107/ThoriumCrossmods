using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public abstract class HomingLotusPro : HomingPro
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

	public override float Distance => 500f;

	public override float Speed => 5f;

	public override bool Slowdown => false;

	public virtual void GetSpawnDustParams(out int type, out Color color)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		type = 88;
		color = Color.Red;
	}

	public virtual void GetDustParams(out int type, out Color color, out float velocityMult)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		type = 88;
		color = Color.Red;
		velocityMult = 0.35f;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void OnSpawn(IEntitySource source)
	{
		((ModProjectile)this).OnSpawn(source);
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override void SafeAI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (!Spawned)
		{
			Spawned = true;
			float num102 = 30f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(1.25f, 6f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				GetSpawnDustParams(out var type, out var color);
				if (type > -1)
				{
					int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, type, 0f, 0f, 0, color, 1.25f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
					Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
				}
			}
		}
		for (int j = 0; j < 3; j++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)j;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)j;
			GetDustParams(out var type2, out var color2, out var velocityMult);
			if (type2 > -1)
			{
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, type2, 0f, 0f, 0, color2, 1.25f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Dust obj = Main.dust[num366];
				obj.velocity *= velocityMult;
				Main.dust[num366].noGravity = true;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft > 172)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y *= 0.8f;
			WobbleTimer++;
			if (WobbleTimer > 1)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -0.25f, 0.25f);
				WobbleTimer = 0;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		GetDustParams(out var type, out var color, out var _);
		if (type > -1)
		{
			for (int k = 0; k < 5; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, type, (float)Main.rand.Next(-1, 1), (float)Main.rand.Next(-1, 1), 0, color, 1f);
				Main.dust[dust].noGravity = true;
			}
		}
	}
}
