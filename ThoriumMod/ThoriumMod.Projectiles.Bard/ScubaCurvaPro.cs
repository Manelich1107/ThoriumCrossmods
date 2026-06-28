using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class ScubaCurvaPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.alpha = 255;
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 2;
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 2; k++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)player).position - new Vector2(0f, 4f) - ((Entity)player).velocity, ((Entity)player).width, ((Entity)player).height - 14, 56, (float)((Entity)player).direction * 35f, 0f, 150, default(Color), 2.15f);
			obj.velocity *= 0.999f;
			obj.noGravity = true;
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (target.CanBeChasedBy((object)null, false) && target.CanBeMoved() && Collision.CanHit(((Entity)target).Center, 1, 1, ((Entity)player).Center, 1, 1) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 25600f && ((Entity)target).position.Y - 40f < ((Entity)player).position.Y && ((Entity)target).position.Y + 40f > ((Entity)player).position.Y)
			{
				if (((Entity)target).position.X > ((Entity)player).position.X && ((Entity)player).direction == 1)
				{
					((Entity)target).velocity.X += 0.05f;
				}
				if (((Entity)target).position.X < ((Entity)player).position.X && ((Entity)player).direction == -1)
				{
					((Entity)target).velocity.X -= 0.05f;
				}
			}
		}
	}
}
