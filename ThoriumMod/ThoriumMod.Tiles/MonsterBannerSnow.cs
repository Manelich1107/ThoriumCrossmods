using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.NPCs.Blizzard;

namespace ThoriumMod.Tiles;

public class MonsterBannerSnow : MonsterBanner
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
				type = ModContent.NPCType<SnowBall>();
				break;
			case 1:
				type = 0;
				break;
			case 2:
				type = ModContent.NPCType<BlizzardBat>();
				break;
			case 3:
				type = ModContent.NPCType<SnowyOwl>();
				break;
			case 4:
				type = ModContent.NPCType<FrostBurnt>();
				break;
			case 5:
				type = ModContent.NPCType<SnowElemental>();
				break;
			case 6:
				type = ModContent.NPCType<SnowFlinxMatriarch>();
				break;
			case 7:
				type = ModContent.NPCType<SnowSinga>();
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
