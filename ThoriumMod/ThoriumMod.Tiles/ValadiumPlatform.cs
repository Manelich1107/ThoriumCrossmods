using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ValadiumPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 249;
	}
}
