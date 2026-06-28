using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class AcidicSaxMist : BardProjectile
{
	public override string Texture => "CalamityMod/Projectiles/Magic/AcidicSaxMist";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 10;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(ModLoader.GetMod("CalamityMod").Find<ModProjectile>("AcidicSaxMist").Type);
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame > Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] = 1f;
			SoundEngine.PlaySound(ref SoundID.Item111, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = -1;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI;
		}
		else
		{
			((ModProjectile)this).Projectile.spriteDirection = 1;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		if (!((((ModProjectile)this).Projectile.ai[0] += 1f) >= 90f))
		{
			return;
		}
		if (((ModProjectile)this).Projectile.alpha < 255)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 5;
			if (((ModProjectile)this).Projectile.alpha > 255)
			{
				((ModProjectile)this).Projectile.alpha = 255;
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else if (((ModProjectile)this).Projectile.alpha > 80)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 30;
			if (((ModProjectile)this).Projectile.alpha < 80)
			{
				((ModProjectile)this).Projectile.alpha = 80;
			}
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("Irradiated").Type, 180, false);
		}
	}
}
