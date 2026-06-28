using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Bard;

public class FishbonePro2 : BardProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 125;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 120;
		fadeOutTime = 20;
		fadeOutSpeed = 3;
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.965f;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 0.15f : (-0.15f));
		if (((ModProjectile)this).Projectile.penetrate != 1)
		{
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				if (((Entity)target).active && !target.dead && target != player && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 1600f)
				{
					target.breath = target.breathMax - 2;
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					projectile3.penetrate--;
					((ModProjectile)this).Projectile.timeLeft = 10;
					break;
				}
			}
		}
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return;
		}
		int oozed = ModContent.BuffType<Oozed>();
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target2 = Main.npc[u];
			if (target2.CanBeChasedBy((object)null, false) && !target2.HasBuff(oozed) && ((Entity)target2).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 2500f)
			{
				target2.AddBuff(oozed, 300, false);
				((ModProjectile)this).Projectile.Kill();
				((ModProjectile)this).Projectile.netUpdate = true;
				break;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		int numDusts = 25;
		for (int i = 0; i < numDusts; i++)
		{
			Vector2 offset = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset * 15f, 302, (Vector2?)Vector2.Zero, 165, default(Color), 2f).noGravity = true;
		}
	}
}
