using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Utilities;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class BrimScytheFirePro : ScythePro
{
	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	public override void SafeSetDefaults()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 26;
		((ModProjectile)this).Projectile.knockBack = 0f;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 40;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		base.rotationSpeed = 0.25f;
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(800f, 800f);
		base.dustCount = 1;
		base.dustType = 60;
		((ModProjectile)this).Projectile.light = 1f;
		((ThoriumProjectile)this).fadeOutTime = 5;
		((ThoriumProjectile)this).fadeOutSpeed = 60;
		base.dustOffset = new Vector2(-350f, 0f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 3f;
		dust.noLight = false;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 300, false);
		if (target.IsHostile() && target.life <= 0 && !((Entity)target).active && Main.player[((ModProjectile)this).Projectile.owner].statLife <= (int)(0.25f * (float)Main.player[((ModProjectile)this).Projectile.owner].statLifeMax2))
		{
			PlayerHelper.HealLife(Main.player[((ModProjectile)this).Projectile.owner], 3 + (int)((float)target.lifeMax * 0.05f), (Player)null, true, true);
		}
	}
}
