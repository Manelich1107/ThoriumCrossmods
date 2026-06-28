using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class WeedEaterPro2 : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.SentryShot[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		fadeOutTime = 20;
		fadeOutSpeed = 10;
		xRotationSpeed = 0.1f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(20, 180, false);
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.5f;
	}

	public override void AI()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			((ModProjectile)this).Projectile.alpha = 100;
			((ModProjectile)this).Projectile.scale = 0.25f;
			((Entity)((ModProjectile)this).Projectile).width = 8;
			((Entity)((ModProjectile)this).Projectile).height = 8;
			SoundEngine.PlaySound(ref SoundID.NPCDeath9, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] > 4f && ((ModProjectile)this).Projectile.scale < 1f)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).width = ((Entity)projectile2).width + 4;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).height = ((Entity)projectile3).height + 4;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.scale += 0.125f;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
	}
}
