using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class MarinePlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 37;
	}
}
