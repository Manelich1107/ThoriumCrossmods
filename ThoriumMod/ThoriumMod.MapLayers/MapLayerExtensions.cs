using Terraria.ModLoader;

namespace ThoriumMod.MapLayers;

public static class MapLayerExtensions
{
	public static string Texture(this ModMapLayer mapLayer)
	{
		return (((object)mapLayer).GetType().Namespace + "." + ((object)mapLayer).GetType().Name).Replace('.', '/');
	}
}
