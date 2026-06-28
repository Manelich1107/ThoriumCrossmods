using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class MonsterBannerMushroom : MonsterBanner
{
	public override void NearbyEffects(int i, int j, bool closer)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (closer)
		{
			return;
		}
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref val)).TileFrameX / 18 == 0)
		{
			int type = ModContent.NPCType<MyceliumMimic>();
			if (type > 0)
			{
				Main.SceneMetrics.NPCBannerBuff[type] = true;
				Main.SceneMetrics.hasBanner = true;
			}
		}
	}
}
