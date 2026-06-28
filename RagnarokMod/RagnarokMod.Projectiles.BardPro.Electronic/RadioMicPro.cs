using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Electronic;

public class RadioMicPro : BardProjectile, ILocalizedModType, IModType
{
	public bool hasHit = false;

	public override string Texture => "Terraria/Images/Projectile_645";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 4;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		return false;
	}

	public override void AI()
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			int dustType = ((((ModProjectile)this).Projectile.ai[0] != 1f) ? 242 : 61);
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale += 0.4f;
			int numDusts = 30;
			for (int i = 0; i < numDusts; i++)
			{
				Vector2 offset = Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)) * new Vector2(6f, 14f) * ((ModProjectile)this).Projectile.scale;
				offset = Utils.RotatedBy(offset, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset, dustType, (Vector2?)Utils.SafeNormalize(offset, Vector2.UnitY), 0, default(Color), 1f);
				dust.noGravity = true;
			}
			((ModProjectile)this).Projectile.ai[1] = -5f;
		}
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(20f * ((ModProjectile)this).Projectile.scale);
		((Entity)((ModProjectile)this).Projectile).Center = center;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			if (!hasHit)
			{
				int proj = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<TendrilStrike>(), ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Main.projectile[proj].ai[1] = ((Entity)target).whoAmI;
				hasHit = true;
				SoundEngine.PlaySound(ref RagnarokModSounds.RadioDemon, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
			}
			target.AddBuff(39, 180, false);
			if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().redglassMonocle)
			{
				target.AddBuff(ModContent.BuffType<Charmed>(), 300, false);
			}
		}
		else
		{
			for (int i = 0; i < 2; i++)
			{
				Vector2 velocity = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * 6f;
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center, velocity, ModContent.ProjectileType<RadioMicShadowBurst>(), ((ModProjectile)this).Projectile.damage / 10, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			target.AddBuff(153, 180, false);
			SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			return Color.LimeGreen;
		}
		return Color.HotPink;
	}
}
