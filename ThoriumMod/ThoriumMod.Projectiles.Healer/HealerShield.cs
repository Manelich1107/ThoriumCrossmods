using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class HealerShield : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public virtual bool AllowPlayer(Player target)
	{
		return true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 6;
	}

	public override void AI()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && ((ModProjectile)this).Projectile.penetrate != 1 && AllowPlayer(target) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 1600f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.penetrate--;
				ThoriumPlayer thoriumTarget = target.GetThoriumPlayer();
				int shieldAmount = (int)((ModProjectile)this).Projectile.ai[0];
				int shieldMaxAmount = (int)((ModProjectile)this).Projectile.ai[1];
				int amount = 0;
				if (thoriumTarget.shieldHealth >= shieldMaxAmount - shieldAmount && thoriumTarget.shieldHealth <= shieldMaxAmount)
				{
					amount = shieldMaxAmount - thoriumTarget.shieldHealth;
				}
				else if (thoriumTarget.shieldHealth < shieldMaxAmount)
				{
					amount = shieldAmount;
				}
				if (amount > 0)
				{
					CombatText.NewText(target.getRect(), new Color(51, 255, 255), amount, false, false);
					thoriumTarget.shieldHealth += amount;
					ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
					thoriumPlayer.totalHealingDarkHeart += amount;
					thoriumPlayer.totalHealingDone += amount;
					target.statLife += amount;
					break;
				}
			}
		}
	}
}
