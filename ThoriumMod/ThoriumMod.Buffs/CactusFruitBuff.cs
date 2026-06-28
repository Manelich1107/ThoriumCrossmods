using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class CactusFruitBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		foreach (int buffType in ThoriumCacheHandler.PlayerStatusBuff)
		{
			player.buffImmune[buffType] = true;
		}
	}
}
