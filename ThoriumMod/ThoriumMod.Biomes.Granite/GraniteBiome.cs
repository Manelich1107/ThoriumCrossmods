using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Biomes.Granite;

public class GraniteBiome : ModBiome
{
	public override int Music => -1;

	public override bool IsBiomeActive(Player player)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!((float)ThoriumWorld.GraniteTiles >= 1600f))
		{
			Point p = Utils.ToTileCoordinates(((Entity)player).Center);
			Tile val = ((Tilemap)(ref Main.tile))[p];
			return ((Tile)(ref val)).WallType == 180;
		}
		return true;
	}
}
