using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class ExecutionerMark05Pro : ScythePro2
{
	public double counter = 0.0;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(188f, 212f);
		((ModProjectile)this).Projectile.timeLeft = 151;
		((ModProjectile)this).Projectile.light = 1f;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 48;
		rotationSpeed = 0.025f;
		scytheCount = 1;
		dustOffset = new Vector2(-35f, 7f);
		dustCount = 24;
		dustType = 88;
		dustType2 = 90;
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref RagnarokModSounds.TSC, (Vector2?)null, (SoundUpdateCallback)null);
		Player player = default(Player);
		((ModProjectile)this).Projectile.TryGetOwner(ref player);
		if (((Entity)((ModProjectile)this).Projectile).direction == 1)
		{
			((ModProjectile)this).Projectile.rotation = (float)Math.PI / 2f * (float)(-((Entity)player).direction);
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = 4.712389f * (float)(-((Entity)player).direction);
		}
	}

	public override void SafeAI()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		counter += 1.0;
		rotationSpeed *= 1.025f;
		if (((ModProjectile)this).Projectile.idStaticNPCHitCooldown > 1 && counter % 3.0 == 0.0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.idStaticNPCHitCooldown--;
		}
		Player player = default(Player);
		if (counter >= 150.0 && ((ModProjectile)this).Projectile.TryGetOwner(ref player))
		{
			Vector2 velocity = -45f * Utils.SafeNormalize(((Entity)player).Center - Main.MouseWorld, Vector2.UnitX);
			Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 10f), velocity, ModContent.ProjectileType<ExecutionerMark05ThrowPro>(), ((ModProjectile)this).Projectile.damage * 20, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 1f, 0f);
			SoundEngine.PlaySound(ref RagnarokModSounds.TSL, (Vector2?)null, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<MiracleBlight>(), 300, false);
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<MiracleBlight>(), 300, true, false);
	}
}
