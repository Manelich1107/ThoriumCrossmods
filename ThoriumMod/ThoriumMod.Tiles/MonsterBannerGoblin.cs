using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class MonsterBannerGoblin : MonsterBanner
{
	public override void NearbyEffects(int i, int j, bool closer)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!closer)
		{
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			int style = ((Tile)(ref val)).TileFrameX / 18;
			int npc = 0;
			switch (style)
			{
			case 0:
				npc = ModContent.NPCType<GoblinTrapper>();
				break;
			case 1:
				npc = ModContent.NPCType<GoblinDrummer>();
				break;
			case 2:
				npc = ModContent.NPCType<GoblinSpiritGuide>();
				break;
			}
			if (npc > 0)
			{
				Main.SceneMetrics.NPCBannerBuff[npc] = true;
				Main.SceneMetrics.hasBanner = true;
			}
		}
	}
}
