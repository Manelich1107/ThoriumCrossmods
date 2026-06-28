using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class CrystalBalloon : BalloonItemBase
{
	public override int ShootType => ModContent.ProjectileType<CrystalBalloonPro>();

	public override int PrimaryIngredientType => 502;

	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}
}
