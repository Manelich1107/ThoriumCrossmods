using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Enums;
using CalamityMod.NPCs.OldDuke;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riff;

public class ToxicSharkronGore : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override string Texture => "CalamityMod/Projectiles/Boss/OldDukeGore";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 4;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 420;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight((int)((((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16f), (int)((((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) / 16f), 0.5f, 0.4f, 0f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha -= 50;
		if (((ModProjectile)this).Projectile.alpha < 0)
		{
			((ModProjectile)this).Projectile.alpha = 0;
		}
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] >= 15f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.1f;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 12f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 12f;
		}
		((ModProjectile)this).Projectile.tileCollide = ((ModProjectile)this).Projectile.timeLeft < 300;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
		MediumMistParticle mist2 = new MediumMistParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity, OldDuke.GlowColor, Color.DarkSlateBlue, Utils.NextFloat(Main.rand, 1f), 200f, 0f);
		((Particle)mist2).AffectedByLight = true;
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity / 2f + new Vector2(Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -1f, 1f)), Color.DarkRed, 20, Utils.NextFloat(Main.rand, 0.2f, 1f), 0.2f, MathHelper.ToRadians(Utils.NextFloat(Main.rand, -2f, 2f)), false, 0f, false, true), false, (GeneralDrawLayer?)null);
		GeneralParticleHandler.SpawnParticle((Particle)(object)mist2, false, (GeneralDrawLayer?)null);
		int blood = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 100, default(Color), 1f);
		Main.dust[blood].noGravity = true;
		Dust obj = Main.dust[blood];
		obj.velocity *= 0f;
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		for (int i = 0; i < 3; i++)
		{
			GeneralParticleHandler.SpawnParticle((Particle)new PointParticle(((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 2f, Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.ToRadians(Utils.NextFloat(Main.rand, -20f, 20f)), default(Vector2)) * Utils.NextFloat(Main.rand, 3f), true, 8, Utils.NextFloat(Main.rand, 1f, 2f), Utils.MultiplyRGBA(Color.DarkRed, new Color(0.3f, 0.3f, 0.3f, 0.3f)), false, true), false, (GeneralDrawLayer?)null);
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 300, false);
		target.AddBuff(ModContent.BuffType<Irradiated>(), 300, false);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		SoundEngine.PlaySound(ref SoundID.NPCDeath12, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 15; i++)
		{
			GeneralParticleHandler.SpawnParticle((Particle)new PointParticle(((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedByRandom(new Vector2(Utils.NextFloat(Main.rand, 10f), 0f), 6.2831854820251465), true, 10, Utils.NextFloat(Main.rand, 0.5f, 1.5f), Color.DarkRed, false, true), false, (GeneralDrawLayer?)null);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CalamityUtils.DrawAfterimagesCentered(((ModProjectile)this).Projectile, Sets.TrailingMode[((ModProjectile)this).Type], lightColor, 1, (Texture2D)null, true, false, 0);
		return false;
	}
}
