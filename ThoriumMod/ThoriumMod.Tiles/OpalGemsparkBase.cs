using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public abstract class OpalGemsparkBase : GemsparkTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 205;
	}
}
