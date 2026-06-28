using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class TestNeedlePro : ThoriumProjectile
{
	public int sweetSpot = 14;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
		fadeOutTime = 10;
		fadeOutSpeed = 20;
		forwardRotation = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return (((ModProjectile)this).Projectile.timeLeft <= sweetSpot) ? (new Color(255, 255, 255, 0) * (0.65f * ((ModProjectile)this).Projectile.Opacity)) : lightColor;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft <= sweetSpot)
		{
			modifiers.SourceDamage *= 1.25f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.timeLeft <= sweetSpot)
		{
			target.AddBuff(20, 300, false);
		}
	}

	public override void AI()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft <= sweetSpot)
		{
			((ModProjectile)this).Projectile.frame = 1;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.penetrate++;
				Gore.NewGoreDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X - 9f, ((Entity)((ModProjectile)this).Projectile).Center.Y - 9f), Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("ThrowerNeedleGore1").Type, 1f).velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0.01f;
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 1, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 150, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}
