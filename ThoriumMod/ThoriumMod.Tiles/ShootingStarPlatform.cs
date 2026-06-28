using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ShootingStarPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 90;
	}
}
