using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public abstract class AquamarineGemsparkBase : GemsparkTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 92;
	}
}
