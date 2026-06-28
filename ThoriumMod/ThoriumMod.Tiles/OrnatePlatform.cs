using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class OrnatePlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 38;
	}
}
