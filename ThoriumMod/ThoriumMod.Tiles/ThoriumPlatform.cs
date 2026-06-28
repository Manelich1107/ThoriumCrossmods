using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ThoriumPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 13;
	}
}
