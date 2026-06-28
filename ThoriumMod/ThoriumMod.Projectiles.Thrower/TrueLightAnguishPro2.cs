using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Utilities;
using ThoriumMod.Buffs;
using ThoriumMod.Core.EntitySources;

namespace ThoriumMod.Projectiles.Thrower;

public class TrueLightAnguishPro2 : ModProjectile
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

	public int WobbleTimer { get; set; }

	public int GivenTime { get; set; }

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

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
		if (source is IEntitySource_HasTimeLeft timeLeftSource)
		{
			GivenTime = timeLeftSource.TimeLeft;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write7BitEncodedInt(GivenTime);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		GivenTime = reader.Read7BitEncodedInt();
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<LightCurse>(), 60, false);
		target.AddBuff(39, 60, false);
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 175, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 5; i++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 75, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 125, default(Color), 1.15f);
			Main.dust[dust2].noGravity = true;
		}
	}

	public override void AI()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		if (!Spawned)
		{
			Spawned = true;
			((ModProjectile)this).Projectile.timeLeft = GivenTime;
		}
		WobbleTimer++;
		if (WobbleTimer > 2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -1f, 1f);
			((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -1f, 1f);
			WobbleTimer = 0;
		}
		int targetIndex = (int)((ModProjectile)this).Projectile.ai[1];
		if (targetIndex < 0 || targetIndex >= Main.maxNPCs)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		NPC npc = Main.npc[targetIndex];
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < 100f)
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
		if (((Entity)npc).active && npc.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < num479 * num479)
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
		if (flag17)
		{
			float num488 = 12f;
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
			for (int i = 0; i < 1; i++)
			{
				float num492 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float num493 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int num494 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, 0f, 175, default(Color), 1.15f);
				Main.dust[num494].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num492;
				Main.dust[num494].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num493;
				Dust obj = Main.dust[num494];
				obj.velocity *= 0f;
				Main.dust[num494].noGravity = true;
			}
			for (int j = 0; j < 2; j++)
			{
				float num495 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)j;
				float num496 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)j;
				int num497 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 75, 0f, 0f, 100, default(Color), 1.75f);
				Main.dust[num497].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num495;
				Main.dust[num497].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num496;
				Dust obj2 = Main.dust[num497];
				obj2.velocity *= 0f;
				Main.dust[num497].noGravity = true;
			}
		}
	}
}
