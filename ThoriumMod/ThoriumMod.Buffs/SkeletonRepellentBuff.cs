using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class SkeletonRepellentBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		foreach (int type in ThoriumCacheHandler.SkeletonRepellentNPCs)
		{
			if (!ContentSamples.NpcsByNetId[type].IsBossOrRelated())
			{
				player.npcTypeNoAggro[type] = true;
			}
		}
	}
}
