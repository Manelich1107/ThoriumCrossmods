using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class ProphecyPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = 3;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).AIType = 52;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 2;
		height = ((Entity)((ModProjectile)this).Projectile).height / 2;
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 100) * 0.75f;
	}

	public override void AI()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			int DustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 57, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0f, 0, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || Main.netMode != 1)
		{
			return;
		}
		if (((ModProjectile)this).Projectile.penetrate > 1)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				if (((Entity)target).active && !target.dead && target != player && target.statLife < target.statLifeMax2 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 784f)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((Entity)player).whoAmI, 6f, (float)((Entity)target).whoAmI, 0f);
					Projectile projectile = ((ModProjectile)this).Projectile;
					projectile.penetrate--;
				}
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft <= 200)
		{
			((ModProjectile)this).Projectile.ThoriumHeal(2, 30f, onHealEffects: true, bonusHealing: true, null, null, ((ModProjectile)this).Projectile.owner);
		}
	}
}
