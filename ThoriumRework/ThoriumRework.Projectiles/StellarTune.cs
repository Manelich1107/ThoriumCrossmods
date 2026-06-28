using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumRework.Projectiles;

public class StellarTune : BardProjectile
{
	public override string Texture => "Terraria/Images/Projectile_856";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = Sets.TrailCacheLength[856];
		Sets.TrailingMode[((ModProjectile)this).Type] = Sets.TrailingMode[856];
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(856);
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("BardDamage");
		((ModProjectile)this).AIType = 856;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Projectile p = new Projectile();
		p.SetDefaults(856);
		p.ai = ((ModProjectile)this).Projectile.ai;
		p.alpha = ((ModProjectile)this).Projectile.alpha;
		p.oldPos = ((ModProjectile)this).Projectile.oldPos;
		p.localAI = ((ModProjectile)this).Projectile.localAI;
		p.timeLeft = ((ModProjectile)this).Projectile.timeLeft;
		p.rotation = ((ModProjectile)this).Projectile.rotation;
		((Entity)p).position = ((Entity)((ModProjectile)this).Projectile).position;
		((Entity)p).velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
		((Entity)p).oldPosition = ((Entity)((ModProjectile)this).Projectile).oldPosition;
		((Entity)p).oldVelocity = ((Entity)((ModProjectile)this).Projectile).oldVelocity;
		Main.instance.DrawProjDirect(p);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
