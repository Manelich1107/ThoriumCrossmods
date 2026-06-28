using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class SonicAmplifierPro3 : BardProjectile
{
	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 256;
		((Entity)((ModProjectile)this).Projectile).height = 256;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return new Color(170, 255, 150, 0) * (0.5f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate((int)(128f * ((ModProjectile)this).Projectile.scale), (int)(128f * ((ModProjectile)this).Projectile.scale));
	}

	public override void AI()
	{
		if (((ModProjectile)this).Projectile.timeLeft == 30)
		{
			((ModProjectile)this).Projectile.scale = 0.5f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.scale += 0.12f;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.alpha += 12;
	}

	public override bool? CanCutTiles()
	{
		return false;
	}
}
