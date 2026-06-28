using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class FossilPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 22;
	}
}
