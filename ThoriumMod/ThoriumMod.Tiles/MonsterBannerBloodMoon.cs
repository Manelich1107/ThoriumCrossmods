using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.NPCs.BloodMoon;

namespace ThoriumMod.Tiles;

public class MonsterBannerBloodMoon : MonsterBanner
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
				type = ModContent.NPCType<Biter>();
				break;
			case 1:
				type = ModContent.NPCType<GraveLimb>();
				break;
			case 2:
				type = ModContent.NPCType<EngorgedEye>();
				break;
			case 3:
				type = 0;
				break;
			case 4:
				type = ModContent.NPCType<Abomination>();
				break;
			case 5:
				type = ModContent.NPCType<BloodyWarg>();
				break;
			case 6:
				type = ModContent.NPCType<BloodMage>();
				break;
			case 7:
				type = ModContent.NPCType<SmotheringShade>();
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
