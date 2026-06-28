using System;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class LostOasis : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 1);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] < 60f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		else
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player target = enumerator.Current;
				if (((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) < 160f && !target.dead && ((ModProjectile)this).Projectile.localAI[2] <= 0f && target.statLife < target.statLifeMax2)
				{
					if (HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], target, 11, 60))
					{
						((ModProjectile)this).Projectile.localAI[2] = 30f;
					}
					GeneralParticleHandler.SpawnParticle((Particle)new MediumMistParticle(((Entity)target).Center, Utils.NextVector2Circular(Main.rand, 16f, 16f), Color.Aquamarine, Color.Blue, Utils.NextFloat(Main.rand, 0.9f, 1.2f), 160f, Utils.NextFloat(Main.rand, 0.03f, -0.03f)), false, (GeneralDrawLayer?)null);
				}
			}
		}
		if (((ModProjectile)this).Projectile.localAI[2] > 0f)
		{
			((ModProjectile)this).Projectile.localAI[2] -= 1f;
		}
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, Color.Aquamarine, 20, ((ModProjectile)this).Projectile.ai[0] / 12f, 0.6f, Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.2f, true, 0f, true, false), false, (GeneralDrawLayer?)null);
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
