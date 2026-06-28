using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class PlatePlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 11;
	}
}
