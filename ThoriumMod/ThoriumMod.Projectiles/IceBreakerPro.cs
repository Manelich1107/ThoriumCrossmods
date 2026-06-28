using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class IceBreakerPro : OctopodPro
{
	public override void SafeSetDefaults()
	{
		dustType = 176;
		dustScale = 1.35f;
		dustNoLight = true;
		shockwaveProjectile = ModContent.ProjectileType<IceBreakerPro2>();
		shockwaveXOffset = 15f;
		shockwaveYOffset = -14f;
	}
}
