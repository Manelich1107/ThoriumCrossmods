using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Utilities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class PocketGuardianPro : HomingPro
{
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
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public override float Distance => float.MaxValue;

	public override float Speed => 10f;

	public override bool Slowdown => false;

	public override bool HomingOnPlayer => true;

	public override bool PlayerCanBeHomedInOn(Player healer, Player player)
	{
		return healer.GetThoriumPlayer().pocketTarget == ((Entity)player).whoAmI;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override bool PreAI()
	{
		bool hasPocketTarget = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().HasPocketTarget;
		if (!hasPocketTarget)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		return hasPocketTarget;
	}

	public override void SafeAI()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().HasPocketTarget)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		WobbleTimer++;
		if (WobbleTimer > 2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -0.75f, 0.75f);
			((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -0.75f, 0.75f);
			WobbleTimer = 0;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 296)
		{
			for (int num363 = 0; num363 < 3; num363++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 89, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Dust obj = Main.dust[num366];
				obj.velocity *= 0f;
				Main.dust[num366].noGravity = true;
			}
		}
	}

	public override void Heal()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!thoriumPlayer.HasPocketTarget)
		{
			return;
		}
		Player target = Main.player[thoriumPlayer.pocketTarget];
		if (((Entity)target).active && !target.dead && target != player && ((ModProjectile)this).Projectile.penetrate > 1 && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 1600f)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((Entity)player).whoAmI, 5f, (float)((Entity)target).whoAmI, 0f);
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.penetrate--;
			((ModProjectile)this).Projectile.timeLeft = 10;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 89, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}
