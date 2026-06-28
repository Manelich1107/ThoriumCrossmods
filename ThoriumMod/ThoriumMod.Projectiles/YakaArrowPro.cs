using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class YakaArrowPro : ModProjectile
{
	private readonly List<int> hitTargets = new List<int>();

	private readonly List<int> foundTargets = new List<int>();

	public const int TimerMax = 60;

	public int timerRefresh;

	public bool allowed;

	public bool fixate;

	public int ExhaustionTimer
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

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.extraUpdates = 4;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = ((ModProjectile)this).Projectile.MaxUpdates * 10;
	}

	public override void AI()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		int oldCount = hitTargets.Count;
		((ModProjectile)this).Projectile.HandleChaining(hitTargets, foundTargets, int.MaxValue);
		int newCount = hitTargets.Count;
		if (newCount < 4 && newCount > oldCount)
		{
			timerRefresh = 60;
		}
		timerRefresh--;
		if (timerRefresh <= 0)
		{
			timerRefresh = 0;
			hitTargets.Clear();
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		for (int num363 = 0; num363 < 2; num363++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
			Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
			Main.dust[num366].noGravity = true;
		}
		ExhaustionTimer++;
		if (ExhaustionTimer > 60)
		{
			ExhaustionTimer = 0;
			thoriumPlayer.throwerExhaustion += 27f;
			if (thoriumPlayer.throwerExhaustion > (float)thoriumPlayer.throwerExhaustionMax)
			{
				thoriumPlayer.throwerExhaustion = thoriumPlayer.throwerExhaustionMax;
				thoriumPlayer.throwerExhaustionPenalty = true;
				SoundEngine.PlaySound(ref SoundID.Drown, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			}
		}
		Vector2 restingPoint = ((Entity)player).Center + new Vector2(0f, -30f);
		if (!allowed)
		{
			((Entity)((ModProjectile)this).Projectile).Center = restingPoint;
			((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			if (!player.channel)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			if (!fixate)
			{
				player.ChangeDir(Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X));
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(restingPoint) > 490000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = restingPoint;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.25f;
			for (int k = 0; k < 8; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 100, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
			return;
		}
		float x = ((Entity)player).Center.X;
		float y = ((Entity)player).Center.Y;
		float distMax = 650f;
		bool hasTarget = false;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false) && !hitTargets.Contains(((Entity)npc).whoAmI) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < distMax * distMax && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
			{
				float num481 = ((Entity)npc).Center.X;
				float num482 = ((Entity)npc).Center.Y;
				float distAbs = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - num482);
				if (distAbs < distMax)
				{
					distMax = distAbs;
					x = num481;
					y = num482;
					hasTarget = true;
					allowed = true;
				}
			}
		}
		if (hasTarget)
		{
			float num488 = 10f;
			Vector2 vector38 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num489 = x - vector38.X;
			float num490 = y - vector38.Y;
			float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
			if (num491 > 0f)
			{
				num491 = num488 / num491;
			}
			num489 *= num491;
			num490 *= num491;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num489) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num490) / 21f;
			fixate = false;
			((ModProjectile)this).Projectile.tileCollide = true;
		}
		else if (!hasTarget && allowed)
		{
			float num492 = 5f;
			Vector2 vector39 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num493 = restingPoint.X - vector39.X;
			float num494 = restingPoint.Y - vector39.Y;
			float num495 = (float)Math.Sqrt(num493 * num493 + num494 * num494);
			if (num495 > 0f)
			{
				num495 = num492 / num495;
			}
			num493 *= num495;
			num494 *= num495;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num493) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num494) / 21f;
			fixate = true;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}
