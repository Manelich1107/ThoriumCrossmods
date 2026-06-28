using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class FractalPro2 : ModProjectile, ILocalizedModType, IModType
{
	public int timer = 0;

	public int dustTimer = 0;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 200;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Nightwither>(), 180, false);
	}

	public override void AI()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		timer++;
		dustTimer++;
		if (dustTimer == 3)
		{
			dustTimer = 0;
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 56, 0f, 0f, 0, default(Color), 1f);
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPCIgnoreTiles(3600f);
		if (npc != null)
		{
			timer = 0;
			((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)npc, 32f, 0.15f);
		}
		if (timer >= 36 && npc == null)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}
}
