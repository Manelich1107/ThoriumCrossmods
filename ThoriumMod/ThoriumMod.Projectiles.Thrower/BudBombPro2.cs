using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class BudBombPro2 : ThoriumProjectile
{
	public int timer;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 240;
		fadeOutTime = 30;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 10;
		target.AddBuff(70, 60, false);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X)) ? 1 : (-1));
	}

	public override void AI()
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		timer++;
		if (timer >= 6)
		{
			timer = -600;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				if (((ModProjectile)this).Projectile.ai[0] > 2f)
				{
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center - Vector2.UnitY * 20f, ((Entity)((ModProjectile)this).Projectile).velocity * 0.01f, ModContent.ProjectileType<BudBombPro3>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, ((ModProjectile)this).Projectile.ai[1] + (float)timer, 0f);
				}
				else
				{
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center - Vector2.UnitY * 32f, ((Entity)((ModProjectile)this).Projectile).velocity * 0.01f, ((ModProjectile)this).Projectile.type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, ((ModProjectile)this).Projectile.ai[0] + 1f, ((ModProjectile)this).Projectile.ai[1] + (float)timer, 0f);
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft > (int)(300f - ((ModProjectile)this).Projectile.ai[1]))
		{
			((ModProjectile)this).Projectile.timeLeft = (int)(300f - ((ModProjectile)this).Projectile.ai[1]);
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
