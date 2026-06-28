using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Dusts;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.String;

public class UnbreakableCombatUkulelePro1 : BardProjectile, ILocalizedModType, IModType
{
	private int counter = 0;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 200;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		counter++;
		float direction = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		direction += (float)Math.PI / 2f;
		((ModProjectile)this).Projectile.rotation = direction;
		if (counter == 5)
		{
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 25, 25, ModContent.DustType<TemplateDust>(), 0f, 0f, 255, new Color(236, 164, 172), 1f);
			counter = 0;
		}
	}
}
