using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class MonsterBannerMeteor : MonsterBanner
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
				type = ModContent.NPCType<SpaceSlime>();
				break;
			case 1:
				type = ModContent.NPCType<UFO>();
				break;
			case 2:
				type = ModContent.NPCType<MartianSentry>();
				break;
			case 3:
				type = ModContent.NPCType<MartianScout>();
				break;
			case 4:
				type = ModContent.NPCType<AstroBeetle>();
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
