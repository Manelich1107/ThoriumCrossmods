using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CelestialPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 87;
	}
}
