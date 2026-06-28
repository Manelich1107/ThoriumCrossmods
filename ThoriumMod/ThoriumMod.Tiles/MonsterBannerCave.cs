using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class MonsterBannerCave : MonsterBanner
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
				type = ModContent.NPCType<EarthenBat>();
				break;
			case 1:
				type = ModContent.NPCType<EarthenGolem>();
				break;
			case 2:
				type = ModContent.NPCType<HoppingSpider>();
				break;
			case 3:
				type = ModContent.NPCType<GildedBat>();
				break;
			case 4:
				type = ModContent.NPCType<GildedSlime>();
				break;
			case 5:
				type = ModContent.NPCType<GildedLycan>();
				break;
			case 6:
				type = ModContent.NPCType<GlitteringGolem>();
				break;
			case 7:
				type = ModContent.NPCType<CoinBagCopper>();
				break;
			case 8:
				type = ModContent.NPCType<LifeCrystalMimic>();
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
