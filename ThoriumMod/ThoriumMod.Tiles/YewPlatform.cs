using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class YewPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 155;
	}
}
