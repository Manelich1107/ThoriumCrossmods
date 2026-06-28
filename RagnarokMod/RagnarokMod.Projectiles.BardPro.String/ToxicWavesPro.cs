using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace RagnarokMod.Projectiles.BardPro.String;

public class ToxicWavesPro : BardProjectile, ILocalizedModType, IModType
{
	public int collide;

	public int collideMax = 1;

	public int duration = 300;

	public override string Texture => "CalamityMod/Projectiles/Boss/SandPoisonCloudOldDuke";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 10;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 2;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 45;
		((Entity)((ModProjectile)this).Projectile).height = 45;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.aiStyle = 72;
		((ModProjectile)this).AIType = 14;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = duration;
		((ModProjectile)this).Projectile.alpha = 0;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void OnSpawn(IEntitySource source)
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.penetrate += PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).bardBounceBonus;
	}

	public override void AI()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.spriteDirection = 1;
		if (((Entity)((ModProjectile)this).Projectile).Center.X < ((Entity)Main.LocalPlayer).Center.X)
		{
			((ModProjectile)this).Projectile.spriteDirection = -1;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.7f, 0f);
		((ModProjectile)this).Projectile.ai[0] += 1f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.ai[0] < (float)(duration - 180))
		{
			GeneralParticleHandler.SpawnParticle((Particle)new GlowOrbParticle(((Entity)((ModProjectile)this).Projectile).Top + new Vector2(Utils.NextFloat(Main.rand, -12f, 12f), 6f), new Vector2(0f, 0f - Utils.NextFloat(Main.rand, 2f)), false, 20, Utils.NextFloat(Main.rand, 0.5f, 1.2f), new Color(100, 255, 0), true, false, true), false, (GeneralDrawLayer?)null);
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] > (float)(duration - 180))
		{
			((ModProjectile)this).Projectile.damage = 0;
		}
		else if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Type])
		{
			((ModProjectile)this).Projectile.Kill();
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.995f;
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 300, false);
		target.AddBuff(ModContent.BuffType<Irradiated>(), 300, false);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 10; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 46, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f).noGravity = true;
		}
		return ((ModProjectile)this).Projectile.Bounce(oldVelocity, collideMax + PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).bardBounceBonus, ref collide);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((Color)(ref lightColor)).R = (byte)(100f * ((ModProjectile)this).Projectile.Opacity);
		((Color)(ref lightColor)).G = (byte)(155f * ((ModProjectile)this).Projectile.Opacity);
		((Color)(ref lightColor)).B = (byte)(55f * ((ModProjectile)this).Projectile.Opacity);
		((Color)(ref lightColor)).A = 0;
		CalamityUtils.DrawProjectileWithBackglow(((ModProjectile)this).Projectile, new Color(20, 60, 26, 0), Color.White, 2f, (Texture2D)null, (Rectangle?)null, (SpriteEffects)0, 0f, 0f);
		CalamityUtils.DrawAfterimagesCentered(((ModProjectile)this).Projectile, Sets.TrailingMode[((ModProjectile)this).Projectile.type], lightColor, 1, (Texture2D)null, true, false, 0);
		return false;
	}
}
