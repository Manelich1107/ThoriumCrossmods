using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class LodestonePlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 9;
	}
}
