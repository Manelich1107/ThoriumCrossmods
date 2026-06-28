using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class FesteringBalloonPro : BalloonProBase
{
	public override Vector3 LightColor => new Vector3(0.4f, 0.25f, 0.1f);

	public override int DustType1 => 262;

	public override int DustType2 => 259;

	public override int ShootProType => ModContent.ProjectileType<FesteringBalloonPro2>();
}
