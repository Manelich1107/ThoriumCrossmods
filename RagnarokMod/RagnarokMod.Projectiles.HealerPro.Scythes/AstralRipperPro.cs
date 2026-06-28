using System;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AstralRipperPro : ScythePro2
{
	public const int StarCount = 24;

	private const int SpawnInterval = 2;

	private bool dying = false;

	private int _readyTimer = 0;

	private bool _clearReleaseFlag = false;

	public override void SafeSetDefaults()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(228f, 232f);
		((ModProjectile)this).Projectile.light = 0.5f;
		dustOffset = new Vector2(0f, 30f);
		dustCount = 4;
		dustType = ModContent.DustType<AstralBlue>();
		dustType2 = ModContent.DustType<AstralOrange>();
	}

	public override void SafeAI()
	{
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		if (_clearReleaseFlag)
		{
			((ModProjectile)this).Projectile.ai[2] = 0f;
			_clearReleaseFlag = false;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		if (((Entity)owner).active && !owner.dead && owner.channel && !dying)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
			if (((ModProjectile)this).Projectile.ai[0] >= 24f && Main.netMode != 1)
			{
				_readyTimer++;
				if (_readyTimer >= 120)
				{
					((ModProjectile)this).Projectile.ai[2] = 1f;
					((ModProjectile)this).Projectile.ai[0] = 0f;
					((ModProjectile)this).Projectile.ai[1] = 0f;
					_readyTimer = 0;
					_clearReleaseFlag = true;
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
			if (((ModProjectile)this).Projectile.ai[0] < 24f && Main.netMode != 1)
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
				if (((ModProjectile)this).Projectile.ai[1] >= 2f)
				{
					((ModProjectile)this).Projectile.ai[1] = 0f;
					float growthFrames = 60f;
					float angle = 0f - (float)Math.PI * 2f * ((ModProjectile)this).Projectile.ai[0] / 24f + 0.06f * ((ModProjectile)this).Projectile.ai[0] * 2f - 0f * growthFrames;
					Projectile star = Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)owner).Center, Vector2.Zero, ModContent.ProjectileType<AstralRipperStarPro>(), ((ModProjectile)this).Projectile.damage / 2, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					star.ai[0] = angle;
					star.ai[1] = ((Entity)((ModProjectile)this).Projectile).whoAmI;
					((ModProjectile)this).Projectile.ai[0] += 1f;
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
		}
		else
		{
			dying = true;
			if (((ModProjectile)this).Projectile.ai[2] != 1f)
			{
				((ModProjectile)this).Projectile.ai[2] = 1f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 180, false);
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 180, true, false);
	}
}
