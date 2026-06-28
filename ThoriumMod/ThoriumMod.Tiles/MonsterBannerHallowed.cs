using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class MonsterBannerHallowed : MonsterBanner
{
	public override void NearbyEffects(int i, int j, bool closer)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!closer)
		{
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			int type;
			switch (((Tile)(ref val)).TileFrameX / 18)
			{
			default:
				return;
			case 0:
				type = ModContent.NPCType<DissonanceSeer>();
				break;
			case 1:
				type = ModContent.NPCType<Spectrumite>();
				break;
			case 2:
				type = 0;
				break;
			case 3:
				type = 0;
				break;
			case 4:
				type = 0;
				break;
			}
			if (type > 0)
			{
				Main.SceneMetrics.NPCBannerBuff[type] = true;
				Main.SceneMetrics.hasBanner = true;
			}
		}
	}
}
