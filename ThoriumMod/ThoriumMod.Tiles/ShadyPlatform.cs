using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ShadyPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 191;
	}
}
