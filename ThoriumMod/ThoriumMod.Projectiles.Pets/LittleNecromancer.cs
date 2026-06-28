using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class LittleNecromancer : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 10;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CharacterPreviewAnimations[((ModProjectile)this).Projectile.type] = Sets.SimpleLoop(0, 5, 4, false).WhenNotSelected((int?)0, (int?)0, (int?)null, (bool?)null).WithOffset(-8f, 0f)
			.WithSpriteDirection(1);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(398);
		((ModProjectile)this).AIType = 398;
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 42;
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].miniMinotaur = false;
		return true;
	}

	public override void AI()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.petAinz = false;
		}
		if (modPlayer.petAinz)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}
}
