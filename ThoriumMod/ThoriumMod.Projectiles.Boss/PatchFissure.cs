using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class PatchFissure : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		fadeOutTime = 10;
	}

	public override void AI()
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
		{
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, -0.5f, ModContent.ProjectileType<FissureCascade2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			else
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, -0.5f, ModContent.ProjectileType<FissureCascade>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		((ModProjectile)this).Projectile.ai[1] = -20f;
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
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
