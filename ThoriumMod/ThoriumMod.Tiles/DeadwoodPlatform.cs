using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class DeadwoodPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 22;
	}
}
