using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class BloodstainedPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 191;
	}
}
