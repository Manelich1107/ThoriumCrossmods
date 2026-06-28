using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class TrueBloodHarvestOrb : ThoriumProjectile
{
	public int flyOut;

	public float rot;

	public int Index => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 150;
		fadeOutTime = 20;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (target.IsHostile())
		{
			Main.player[((ModProjectile)this).Projectile.owner].HealLife(2);
		}
	}

	public override void AI()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).velocity.X = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X);
		rot += (float)Utils.ToDirectionInt(((Entity)player).direction > 0) * 0.2f;
		flyOut++;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + Utils.RotatedBy(new Vector2(0f, (float)flyOut), (double)(rot + (float)Index * (float)Math.PI), default(Vector2));
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		int num234 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 100, default(Color), 1.4f);
		Dust obj = Main.dust[num234];
		obj.velocity *= 0.2f;
		Main.dust[num234].noGravity = true;
	}
}
