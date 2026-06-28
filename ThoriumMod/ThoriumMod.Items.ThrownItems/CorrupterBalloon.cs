using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class CorrupterBalloon : BalloonItemBase
{
	public override int ShootType => ModContent.ProjectileType<CorrupterBalloonPro>();

	public override int PrimaryIngredientType => 522;

	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}
}
