using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class BannerMoraleHeartPro : ThoriumProjectile
{
	public int activeTimer;

	public bool tileCollide;

	public int ParentWhoAmI => (int)((ModProjectile)this).Projectile.ai[1];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 1800;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			return new Color(activeTimer, activeTimer, activeTimer, 50) * 1f;
		}
		return Color.Transparent;
	}

	public override void AI()
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile banner = Main.projectile[i];
				if (banner.owner == ((ModProjectile)this).Projectile.owner && ParentWhoAmI == ((Entity)banner).whoAmI && banner.type == ModContent.ProjectileType<BannerPro>() && !((Entity)banner).active)
				{
					((ModProjectile)this).Projectile.Kill();
					return;
				}
			}
		}
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * -0.1f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.25f;
		if (tileCollide)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
		}
		if (activeTimer >= 255)
		{
			if (activeTimer > 255)
			{
				for (int j = 0; j < 8; j++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -1f, 1f), 0, default(Color), 1f).noGravity = true;
				}
			}
			activeTimer = 255;
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				if (((Entity)target).active && !target.dead && target.statLife < target.statLifeMax2 && ((Entity)target).whoAmI == (int)((ModProjectile)this).Projectile.ai[0] && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 1600f)
				{
					if (Main.myPlayer == ((Entity)target).whoAmI)
					{
						target.HealLife(MoraleBanner.Heal);
					}
					SoundEngine.PlaySound(ref SoundID.Item85, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					for (int l = 0; l < 8; l++)
					{
						Dust.NewDustDirect(((Entity)target).Center, 20, 20, 90, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1f).noGravity = true;
					}
					((ModProjectile)this).Projectile.Kill();
					return;
				}
			}
		}
		else
		{
			activeTimer += 4;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha += ((((ModProjectile)this).Projectile.timeLeft < 20) ? 10 : 0);
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return ((ModProjectile)this).TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		tileCollide = true;
		return false;
	}
}
