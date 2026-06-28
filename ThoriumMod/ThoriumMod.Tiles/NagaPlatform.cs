using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class NagaPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 193;
	}
}
