using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class GingerbreadPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 210;
	}
}
