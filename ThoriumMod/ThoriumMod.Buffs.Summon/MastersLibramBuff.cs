using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Summon;

public class MastersLibramBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		foreach (int book in ThoriumCacheHandler.ProjMastersLibram)
		{
			if (player.ownedProjectileCounts[book] > 0)
			{
				modPlayer.minionMastersLibram = true;
				break;
			}
		}
		if (!modPlayer.minionMastersLibram)
		{
			player.DelBuff(buffIndex);
			buffIndex--;
		}
		else
		{
			player.buffTime[buffIndex] = 18000;
		}
	}
}
