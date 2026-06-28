using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class VoidPlanterPro : ModProjectile
{
	public const int Empowered = 2;

	public int EmpowerStage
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

	public int EmpowerTimer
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

	public int TotalCounter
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

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 10;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.alpha = 150;
		((ModProjectile)this).Projectile.light = 0.5f;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (TotalCounter == 3 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.netUpdate = true;
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			int DustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 65, 0f, 0f, 100, default(Color), 1f);
			Main.dust[DustID].noGravity = true;
		}
		if (EmpowerStage < 2)
		{
			EmpowerTimer++;
			if (EmpowerTimer >= 300)
			{
				for (int i = 0; i < 20; i++)
				{
					int num6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 62, 0f, 0f, 0, default(Color), 1.5f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-50, 51);
					int num8 = Main.rand.Next(-50, 51);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.06f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.06f;
				}
				EmpowerStage++;
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.frame++;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.alpha -= 50;
				EmpowerTimer = 0;
			}
			return;
		}
		((ModProjectile)this).Projectile.ThoriumHeal(0, 30f, onHealEffects: true, bonusHealing: false, delegate(Player healer, Player target, ref int heals, ref int selfHeals)
		{
			ThoriumPlayer thoriumPlayer = target.GetThoriumPlayer();
			int empowerStage = EmpowerStage;
			EmpowerStage = empowerStage + 1;
			float num9 = (float)player.GetThoriumPlayer().healBonus * 0.05f;
			if (num9 > 0.5f)
			{
				num9 = 0.5f;
			}
			heals = (int)((float)thoriumPlayer.damageTakenVoidPlanter * num9);
			thoriumPlayer.damageTakenVoidPlanter = 0;
		}, (Player target) => target.GetThoriumPlayer().damageTakenVoidPlanter >= 2, -1, ignoreHealer: false);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (EmpowerStage > 2)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath58, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		for (int u = 0; u < 20; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 62, Utils.NextFloat(Main.rand, -15f, 15f), Utils.NextFloat(Main.rand, -15f, 15f), 0, default(Color), 2f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void PostAI()
	{
		if (EmpowerStage >= 2)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 4)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 10)
			{
				((ModProjectile)this).Projectile.frame = 2;
			}
		}
	}
}
