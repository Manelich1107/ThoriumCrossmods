using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class LaserCloud : ModProjectile
{
	public int LaserWhoAmI
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value + 1;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.75f;
	}

	public override void AI()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X <= 0f);
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (Utils.NextBool(Main.rand, 3))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 62, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 125, default(Color), 1f);
			Main.dust[DustID].noGravity = true;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 4f, 0f, 14f, ModContent.ProjectileType<VoidLaserPro>(), 40, 0f, ((ModProjectile)this).Projectile.owner, (float)((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f);
			}
			((ModProjectile)this).Projectile.ai[1] = -360f;
		}
		if (LaserWhoAmI <= -1 && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			LaserWhoAmI = Projectile.NewProjectile(source, new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 4f), new Vector2(0f, 14f), ModContent.ProjectileType<VoidLaserPro>(), 40, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			bool kill = true;
			if (LaserWhoAmI > -1 && LaserWhoAmI <= Main.maxProjectiles)
			{
				Projectile laser = Main.projectile[LaserWhoAmI];
				if (((Entity)laser).active && laser.type == ModContent.ProjectileType<VoidLaserPro>())
				{
					kill = false;
				}
			}
			if (kill)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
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
