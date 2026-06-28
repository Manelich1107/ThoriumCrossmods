using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class WarForgeAnvilHeal : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 4;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.penetrate == 1)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
			{
				return;
			}
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				if (((Entity)target).active && !target.dead && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 6400f && ((ModProjectile)this).Projectile.penetrate != 1)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealerShield>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)(3 + player.GetThoriumPlayer().healBonus), 25f, 0f);
					Projectile projectile = ((ModProjectile)this).Projectile;
					projectile.penetrate--;
					break;
				}
			}
		}
	}
}
