using Terraria.ModLoader;

namespace ThoriumMod.MapLayers;

internal abstract class ModMapLayerLocalized : ModMapLayer, ILocalizedModType, IModType
{
	public string LocalizationCategory => "MapLayers";
}
