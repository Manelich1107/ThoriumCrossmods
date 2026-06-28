using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class WyvernPet : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 11;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CharacterPreviewAnimations[((ModProjectile)this).Projectile.type] = Sets.SimpleLoop(1, 6, 5, false).WhenNotSelected((int?)0, (int?)0, (int?)null, (bool?)null).WithOffset(-36f, 0f)
			.WithSpriteDirection(-1);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(334);
		((ModProjectile)this).AIType = 334;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 42;
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].puppy = false;
		return true;
	}

	public override void AI()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.petWyvern = false;
		}
		if (modPlayer.petWyvern)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}
}
