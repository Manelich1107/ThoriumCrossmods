using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class FesteringBalloon : BalloonItemBase
{
	public override int ShootType => ModContent.ProjectileType<FesteringBalloonPro>();

	public override int PrimaryIngredientType => 1332;

	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}
}
