using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class CoralPolearmPro2 : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).AIType = 14;
		fadeOutTime = 30;
		fadeOutSpeed = 5;
		forwardRotation = true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 12;
		if (Utils.NextBool(Main.rand, 5))
		{
			target.AddBuff(ModContent.BuffType<Gouge>(), 30, false);
		}
	}

	public override void AI()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			SoundStyle val = SoundID.Item101;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.75f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 0f)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.01f, ModContent.ProjectileType<CoralPolearmPro3>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				((ModProjectile)this).Projectile.ai[1] = -4f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.01f, ModContent.ProjectileType<CoralPolearmPro2Dummy>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
