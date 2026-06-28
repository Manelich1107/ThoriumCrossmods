using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CursedPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 95;
	}
}
