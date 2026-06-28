using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles;

public class CoralPolearmPro3 : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).AIType = 14;
		forwardRotation = true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 12;
		if (Utils.NextBool(Main.rand, 5))
		{
			target.AddBuff(ModContent.BuffType<Gouge>(), 30, false);
		}
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.Opacity += 0.05f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Color[] dustColor = (Color[])(object)new Color[3]
		{
			new Color(255, 183, 220),
			new Color(105, 255, 164),
			new Color(111, 251, 255)
		};
		Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<CoralDust>(), ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.75f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.75f, 0, Utils.Next<Color>(Main.rand, dustColor), 1.2f);
	}
}
