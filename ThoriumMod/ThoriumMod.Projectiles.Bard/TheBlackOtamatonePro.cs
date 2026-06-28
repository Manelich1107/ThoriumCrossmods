using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class TheBlackOtamatonePro : BardProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3600;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		float spotX = ((Entity)((ModProjectile)this).Projectile).Center.X;
		float spotY = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile sister = Main.projectile[i];
				if (((Entity)sister).active && sister.type == ((ModProjectile)this).Projectile.type && sister.ai[0] == 2f && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)sister).Center) < 250000f)
				{
					spotX = ((Entity)sister).Center.X;
					spotY = ((Entity)sister).Center.Y + 8f;
				}
			}
		}
		else
		{
			for (int j = 0; j < Main.maxProjectiles; j++)
			{
				Projectile sister2 = Main.projectile[j];
				if (((Entity)sister2).active && sister2.type == ((ModProjectile)this).Projectile.type && sister2.ai[0] == 1f && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)sister2).Center) < 250000f)
				{
					spotX = ((Entity)sister2).Center.X;
					spotY = ((Entity)sister2).Center.Y + 8f;
				}
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X < spotX);
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && spotX != ((Entity)((ModProjectile)this).Projectile).Center.X)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 10f)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f, 0f, 0f, ModContent.ProjectileType<TheBlackOtamatonePro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, spotX, spotY, 0f);
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 3f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
			if (((ModProjectile)this).Projectile.frame >= 2)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 8; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 54, (float)Main.rand.Next(-5, 6), (float)Main.rand.Next(-5, 6), 0, default(Color), 2f).noGravity = true;
		}
	}
}
