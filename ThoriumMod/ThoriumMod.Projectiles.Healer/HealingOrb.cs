using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public abstract class HealingOrb : HomingPro
{
	public float speedGain;

	public override float Speed => speedGain;

	public override bool HomingOnPlayer => true;

	public override float Distance => 500f;

	public virtual int HealAmountMax => 4;

	public virtual void GetKillDustParams(out int type, out int alpha, out float scale)
	{
		type = 87;
		alpha = 0;
		scale = 1f;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeInSpeed = 15;
		fadeOutTime = 20;
		fadeOutSpeed = 10;
	}

	public override void Heal()
	{
		((ModProjectile)this).Projectile.ThoriumHeal(0, 30f, onHealEffects: true, bonusHealing: false, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			healAmount = Math.Min(thoriumPlayer.healBonus, HealAmountMax);
			SoundEngine.PlaySound(ref SoundID.Item85, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			float num = 10f;
			for (int i = 0; (float)i < num; i++)
			{
				Vector2 val = Vector2.UnitX * 0f;
				val += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num)), default(Vector2)) * new Vector2(10f, 10f);
				val = Utils.RotatedBy(val, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				GetKillDustParams(out var type, out var alpha, out var scale);
				if (type > -1)
				{
					int num2 = Dust.NewDust(((Entity)target).Center, 0, 0, type, 0f, 0f, alpha, default(Color), scale);
					Main.dust[num2].noGravity = true;
					Main.dust[num2].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(val, Vector2.UnitY) * 4f;
				}
			}
		}, null, -1, ignoreHealer: false);
	}

	public override void SafeAI()
	{
		if (speedGain < 7.5f)
		{
			speedGain += 0.25f;
		}
		int dir = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)dir * (speedGain / 20f);
		((ModProjectile)this).Projectile.spriteDirection = -dir;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 175) * 0.75f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
