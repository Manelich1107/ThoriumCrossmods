using System;
using CalamityMod;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riffs;

public class InfectedSporeFire : BardProjectile
{
	public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

	public static int Lifetime => 45;

	public ref float Time => ref ((ModProjectile)this).Projectile.ai[0];

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 6);
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.MaxUpdates = 3;
		((ModProjectile)this).Projectile.timeLeft = Lifetime;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
	}

	public override void AI()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		Time += 1f;
		if (Time >= 6f)
		{
			((ModProjectile)this).Projectile.scale = 1.5f * MathHelper.Clamp((Time - 6f) / 30f, 0f, 1f);
			float smokeRot = MathHelper.ToRadians(3f);
			Color smokeColor = Color.Lerp(new Color(30, 80, 20), new Color(40, 10, 50), 0.5f + 0.3f * MathF.Sin(Main.GlobalTimeWrappedHourly * 5f));
			Particle smoke = (Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, smokeColor, 20, ((ModProjectile)this).Projectile.scale * Utils.NextFloat(Main.rand, 0.6f, 1.2f), 0.8f, smokeRot, false, 0f, true, false);
			GeneralParticleHandler.SpawnParticle(smoke, false, (GeneralDrawLayer?)null);
			if (Utils.NextBool(Main.rand, 4))
			{
				Color glowColor = Color.Lerp(smokeColor, new Color(80, 160, 30), 0.3f);
				Particle smokeGlow = (Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, glowColor, 15, ((ModProjectile)this).Projectile.scale * Utils.NextFloat(Main.rand, 0.4f, 0.7f), 0.8f, smokeRot, true, 0.005f, false, false);
				GeneralParticleHandler.SpawnParticle(smokeGlow, false, (GeneralDrawLayer?)null);
			}
			if (Utils.NextBool(Main.rand, 3))
			{
				Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 75, (Vector2?)(((Entity)((ModProjectile)this).Projectile).velocity * 0.3f + Utils.NextVector2Circular(Main.rand, 1f, 1f)), 80, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.4f));
				d.noGravity = true;
			}
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f * ((ModProjectile)this).Projectile.scale, 0.3f * ((ModProjectile)this).Projectile.scale, 0.05f * ((ModProjectile)this).Projectile.scale);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return CalamityUtils.CircularHitboxCollision(((Entity)((ModProjectile)this).Projectile).Center, 52f * ((ModProjectile)this).Projectile.scale * 0.5f, targetHitbox);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(39, 300, false);
	}
}
