using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class DistressCallerPro : ModProjectile
{
	public int counter;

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

	public float RotationTimer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 50;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void AI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		if (LaserWhoAmI <= -1 && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			LaserWhoAmI = Projectile.NewProjectile(source, new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 6f), Vector2.UnitY * 8f, ModContent.ProjectileType<DistressCallerProBeam>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			Main.projectile[LaserWhoAmI].originalDamage = ((ModProjectile)this).Projectile.originalDamage;
		}
		float rotationStep = 0.015f;
		float rotationMax = 0.075f;
		if (RotationTimer >= 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += rotationStep;
			if (((ModProjectile)this).Projectile.rotation > rotationMax)
			{
				RotationTimer = -1f;
			}
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += 0f - rotationStep;
			if (((ModProjectile)this).Projectile.rotation < 0f - rotationMax)
			{
				RotationTimer = 1f;
			}
		}
		counter++;
		if (counter % 5 == 0)
		{
			Rectangle centeredRectangle = Utils.CenteredRectangle(new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 10f), new Vector2(20f));
			for (int k = 0; k < 8; k++)
			{
				int dust = Dust.NewDust(Utils.TopLeft(centeredRectangle), centeredRectangle.Width, centeredRectangle.Height, 89, 0f, 8f, 125, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			bool kill = true;
			if (LaserWhoAmI > -1 && LaserWhoAmI <= Main.maxProjectiles)
			{
				Projectile laser = Main.projectile[LaserWhoAmI];
				if (((Entity)laser).active && laser.owner == ((ModProjectile)this).Projectile.owner && laser.type == ModContent.ProjectileType<DistressCallerProBeam>())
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
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 4)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return true;
	}
}
