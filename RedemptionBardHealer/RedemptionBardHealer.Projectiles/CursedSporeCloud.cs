using Terraria;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class CursedSporeCloud : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_228";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = Main.projFrames[228];
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				10,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= Main.projFrames[((ModProjectile)this).Type] * 3)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 3;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.98f;
		if (((ModProjectile)this).Projectile.timeLeft < 7)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 150)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 15;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(20, 120, false);
	}

	public override bool? CanDamage()
	{
		if (((ModProjectile)this).Projectile.timeLeft >= 45 || ((ModProjectile)this).Projectile.timeLeft <= 15)
		{
			return false;
		}
		return null;
	}
}
