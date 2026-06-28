using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class ThrombosisPro3 : MantisPro2
{
	public override string Texture => ((ModProjectile)ModContent.GetInstance<MantisPro2>()).Texture;
}
