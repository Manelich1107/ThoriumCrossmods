using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class PermafrostPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 165;
	}
}
