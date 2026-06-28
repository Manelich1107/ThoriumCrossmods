using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class DavyJonesLockBoxPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 11;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(334);
		((ModProjectile)this).AIType = 334;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].puppy = false;
		return true;
	}

	public override void AI()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.lightPetDavyJonesLockBox = false;
		}
		if (modPlayer.lightPetDavyJonesLockBox)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			if (modPlayer.goldValue >= 10000)
			{
				modPlayer.goldValue = 0;
				modPlayer.DropCoins(((Entity)((ModProjectile)this).Projectile).Center, 10000f, ref modPlayer.petDavyJonesLockBoxMoney);
			}
			if (modPlayer.silverValue >= 1000)
			{
				modPlayer.silverValue = 0;
				modPlayer.DropCoins(((Entity)((ModProjectile)this).Projectile).Center, 100f, ref modPlayer.petDavyJonesLockBoxMoney);
			}
			if (modPlayer.copperValue >= 100)
			{
				modPlayer.copperValue = 0;
				modPlayer.DropCoins(((Entity)((ModProjectile)this).Projectile).Center, 1f, ref modPlayer.petDavyJonesLockBoxMoney);
			}
		}
	}
}
