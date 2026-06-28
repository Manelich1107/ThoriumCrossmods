using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ScarletPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 148;
	}
}
