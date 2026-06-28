using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class MonsterBannerUnderworld : MonsterBanner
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
				type = ModContent.NPCType<BoneFlayer>();
				break;
			case 1:
				type = ModContent.NPCType<MoltenMortar>();
				break;
			case 2:
				type = ModContent.NPCType<InfernalHound>();
				break;
			case 3:
				type = ModContent.NPCType<UnderworldPot1>();
				break;
			case 4:
				type = ModContent.NPCType<FlamekinCaster>();
				break;
			case 5:
				type = ModContent.NPCType<HellBringerMimic>();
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
