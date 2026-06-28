using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class FishRepellentBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		foreach (int type in ThoriumCacheHandler.FishRepellentNPCs)
		{
			if (!ContentSamples.NpcsByNetId[type].IsBossOrRelated())
			{
				player.npcTypeNoAggro[type] = true;
			}
		}
	}
}
