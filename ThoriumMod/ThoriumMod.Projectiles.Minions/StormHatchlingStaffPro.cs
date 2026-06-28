using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class StormHatchlingStaffPro : HoverShooter
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.netImportant = true;
		((Entity)((ModProjectile)this).Projectile).width = 42;
		((Entity)((ModProjectile)this).Projectile).height = 42;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).DrawOffsetX = -36 + ((Entity)((ModProjectile)this).Projectile).width / 2;
		chaseAccel = 15f;
		inertia = 40f;
		shoot = ModContent.ProjectileType<Spark>();
		shootSpeed = 1f;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 2;
		height = ((Entity)((ModProjectile)this).Projectile).height / 2;
		return true;
	}

	public override void CheckActive()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.minionStormHatchlingStaff = false;
		}
		if (modPlayer.minionStormHatchlingStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void SelectFrame()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 5)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
