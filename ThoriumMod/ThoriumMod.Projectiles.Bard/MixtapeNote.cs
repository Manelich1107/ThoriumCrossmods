using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Bard;

public class MixtapeNote : BardProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 30;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.75f * (0.1f * (float)((ModProjectile)this).Projectile.timeLeft);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<Singed>(), 90, false);
		for (int u = 0; u < 15; u++)
		{
			int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 127, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 0.75f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void AI()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.rotation = 0f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.94f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = -1;
		}
		else
		{
			((ModProjectile)this).Projectile.spriteDirection = 1;
		}
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 127, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		return true;
	}
}
