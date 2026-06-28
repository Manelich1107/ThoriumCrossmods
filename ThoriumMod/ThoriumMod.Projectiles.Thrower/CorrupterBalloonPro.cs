using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class CorrupterBalloonPro : BalloonProBase
{
	public override Vector3 LightColor => new Vector3(0.1f, 0.4f, 0.1f);

	public override int DustType1 => 75;

	public override int DustType2 => 157;

	public override int ShootProType => ModContent.ProjectileType<CorrupterBalloonPro2>();
}
