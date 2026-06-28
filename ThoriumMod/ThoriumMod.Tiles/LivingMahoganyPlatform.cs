using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class LivingMahoganyPlatform : PlatformTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 78;
	}
}
