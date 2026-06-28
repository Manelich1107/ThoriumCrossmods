using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class LotusPro : BaseLotusPro<LotusPro2>
{
	public bool charged;

	public override int ShootPeriod => 90;

	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void GetVisualParams(out int dustType, out int goreType)
	{
		dustType = 254;
		goreType = ((ModType)this).Mod.Find<ModGore>("SakuraLeaves").Type;
	}

	public override void DoShoot()
	{
		if (((ModProjectile)this).Projectile.timeLeft >= 120)
		{
			base.DoShoot();
		}
	}

	public override void SafeAI()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && empower >= 3 && ((ModProjectile)this).Projectile.timeLeft < 120)
		{
			if (((ModProjectile)this).Projectile.frame == 3 && charged)
			{
				ShootMethod();
				SoundEngine.PlaySound(ref SoundID.SplashWeak, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				charged = false;
			}
			else
			{
				charged = true;
			}
		}
	}

	public override void FindFrame()
	{
		if (((ModProjectile)this).Projectile.timeLeft >= 120)
		{
			((ModProjectile)this).Projectile.frame = empower;
		}
		else if (empower >= 3 && ((ModProjectile)this).Projectile.timeLeft < 120)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 5)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 6)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
