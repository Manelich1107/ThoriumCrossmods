using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class AbyssalBunny : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 8;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CharacterPreviewAnimations[((ModProjectile)this).Projectile.type] = Sets.SimpleLoop(0, 6, 4, false).WhenNotSelected((int?)0, (int?)0, (int?)null, (bool?)null).WithOffset(-12f, 0f)
			.WithSpriteDirection(-1);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(111);
		((ModProjectile)this).AIType = 111;
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 36;
	}

	public override void AI()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.petAbyssalBunny = false;
		}
		if (modPlayer.petAbyssalBunny)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}
}
