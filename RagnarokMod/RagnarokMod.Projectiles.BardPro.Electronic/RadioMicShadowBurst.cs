using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Electronic;

public class RadioMicShadowBurst : BardProjectile, ILocalizedModType, IModType
{
	public override string Texture => "Terraria/Images/Projectile_645";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override bool PreDraw(ref Color lightColor)
	{
		return false;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 4;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.3f;
		int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, 0f, 150, Color.Black, 1.2f);
		Main.dust[dust].noGravity = true;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(153, 180, false);
		if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().redglassMonocle)
		{
			target.AddBuff(ModContent.BuffType<Charmed>(), 300, false);
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.Black;
	}
}
