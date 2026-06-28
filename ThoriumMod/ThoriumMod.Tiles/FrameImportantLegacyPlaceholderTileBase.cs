using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

/// <summary>
/// For legacy compatibility, this exists to safely load certain tiles that falsely had frameImportant set to true (as removing that corrupts the world).
/// Motivation: prevents block swap
/// </summary>
public abstract class FrameImportantLegacyPlaceholderTileBase : ModTile
{
	public override string Texture => "ThoriumMod/Tiles/FrameImportantLegacyPlaceholderTile";

	public abstract int ConvertToType { get; }

	public override void SetStaticDefaults()
	{
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		FrameImportantLegacyPlaceholderTileSystem.AddToMap(((ModBlockType)this).Type, ConvertToType);
	}
}
