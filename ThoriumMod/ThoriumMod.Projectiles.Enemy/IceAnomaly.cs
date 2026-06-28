using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Enemy;

public class IceAnomaly : ModProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 102;
		((Entity)((ModProjectile)this).Projectile).height = 92;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 50;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.coldDamage = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 15;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 14;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(44, 180, false, false);
		target.AddBuff(46, 300, false, false);
	}

	public override void AI()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			SoundStyle val = SoundID.Item30;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.8f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.timeLeft == 11)
		{
			((ModProjectile)this).Projectile.scale = 1f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 9)
		{
			((ModProjectile)this).Projectile.scale = 1.4f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 7)
		{
			((ModProjectile)this).Projectile.scale = 0.8f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 5)
		{
			((ModProjectile)this).Projectile.scale = 0.5f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 2)
		{
			((ModProjectile)this).Projectile.scale = 0.3f;
		}
	}
}
