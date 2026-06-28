using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class CrystalBalloonPro : BalloonProBase
{
	public override Vector3 LightColor => new Vector3(0.3f, 0.1f, 0.4f);

	public override int DustType1 => 205;

	public override int DustType2 => 113;

	public override int ShootProType => ModContent.ProjectileType<CrystalBalloonPro2>();
}
