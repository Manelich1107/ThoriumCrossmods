using System;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class HydrothermalOasis : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 1);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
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
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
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
				if (((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) < 160f && !target.dead && ((ModProjectile)this).Projectile.localAI[2] <= 0f && target.statLife < target.statLifeMax2 && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], target, 1, 180))
				{
					((ModProjectile)this).Projectile.localAI[2] = 20f;
				}
			}
		}
		if (((ModProjectile)this).Projectile.localAI[2] > 0f)
		{
			((ModProjectile)this).Projectile.localAI[2] -= 1f;
		}
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, Color.Lerp(Color.DarkOrange, Color.DarkBlue, Math.Abs(Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI * 2f * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).X)), 15, ((ModProjectile)this).Projectile.ai[0] / 12f, 0.6f, Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.3f, true, 0f, true, false), false, (GeneralDrawLayer?)null);
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
