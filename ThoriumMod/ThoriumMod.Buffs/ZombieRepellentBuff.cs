using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class ZombieRepellentBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		foreach (int type in ThoriumCacheHandler.ZombieRepellentNPCs)
		{
			if (!ContentSamples.NpcsByNetId[type].IsBossOrRelated())
			{
				player.npcTypeNoAggro[type] = true;
			}
		}
	}
}
