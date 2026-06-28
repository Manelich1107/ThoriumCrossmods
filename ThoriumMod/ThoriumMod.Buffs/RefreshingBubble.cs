using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class RefreshingBubble : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.ignoreWater = true;
		if (player.breath <= player.breathMax + 2)
		{
			player.breath = player.breathMax + 3;
		}
	}
}
