using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class WhiteDwarfPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 107;
	}
}
