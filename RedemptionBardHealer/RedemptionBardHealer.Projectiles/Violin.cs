using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class Violin : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 44;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
	}

	public override void AI()
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ModItem modItem = player.HeldItem.ModItem;
		if (!(((modItem != null) ? ((ModType)modItem).Mod.Name : null) != "ThoriumMod"))
		{
			ModItem modItem2 = player.HeldItem.ModItem;
			if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) != "Violin"))
			{
				((ModProjectile)this).Projectile.timeLeft = 2;
				goto IL_0076;
			}
		}
		((ModProjectile)this).Projectile.Kill();
		goto IL_0076;
		IL_0076:
		if (((ModProjectile)this).Projectile.frame > 0 || player.itemTime > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			if (++projectile.frameCounter >= player.itemTimeMax / Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				if (++projectile2.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
				{
					((ModProjectile)this).Projectile.frame = 0;
				}
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2(16f * (float)((Entity)player).direction, 4f);
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
