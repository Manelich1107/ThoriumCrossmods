using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class EvergreenPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 93;
	}
}
