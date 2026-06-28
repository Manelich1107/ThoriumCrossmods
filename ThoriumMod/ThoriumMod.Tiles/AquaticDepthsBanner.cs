using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;

namespace ThoriumMod.Tiles;

public class AquaticDepthsBanner : MonsterBanner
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
				type = ModContent.NPCType<Sharptooth>();
				break;
			case 1:
				type = ModContent.NPCType<Hammerhead>();
				break;
			case 2:
				type = ModContent.NPCType<Barracuda>();
				break;
			case 3:
				type = ModContent.NPCType<GigaClam>();
				break;
			case 4:
				type = ModContent.NPCType<ManofWar>();
				break;
			case 5:
				type = ModContent.NPCType<Octopus>();
				break;
			case 6:
				type = ModContent.NPCType<MorayHead>();
				break;
			case 7:
				type = ModContent.NPCType<FeedingFrenzy>();
				break;
			case 8:
				type = ModContent.NPCType<CrownofThorns>();
				break;
			case 9:
				type = ModContent.NPCType<VoltEelHead>();
				break;
			case 10:
				type = ModContent.NPCType<AquaticHallucination>();
				break;
			case 11:
				type = ModContent.NPCType<Kraken>();
				break;
			case 12:
				type = ModContent.NPCType<PutridSerpent>();
				break;
			case 13:
				type = ModContent.NPCType<VampireSquid>();
				break;
			case 14:
				type = ModContent.NPCType<Blobfish>();
				break;
			case 15:
				type = ModContent.NPCType<Blowfish>();
				break;
			case 16:
				type = ModContent.NPCType<AbyssalAngler2>();
				break;
			case 17:
				type = ModContent.NPCType<SubmergedMimic>();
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
