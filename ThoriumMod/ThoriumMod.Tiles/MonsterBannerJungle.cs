using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class MonsterBannerJungle : MonsterBanner
{
	public override void NearbyEffects(int i, int j, bool closer)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!closer)
		{
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			int type;
			switch (((Tile)(ref val)).TileFrameX / 18)
			{
			default:
				return;
			case 0:
				type = 0;
				break;
			case 1:
				type = ModContent.NPCType<MahoganyEnt>();
				break;
			case 2:
				type = ModContent.NPCType<MudMan>();
				break;
			case 3:
				type = ModContent.NPCType<ArmyAnt>();
				break;
			case 4:
				type = ModContent.NPCType<StrangeBulb>();
				break;
			case 5:
				type = ModContent.NPCType<MossWasp>();
				break;
			case 6:
				type = ModContent.NPCType<MossWasp>();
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
