using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class ThoriumGlobalBuff : GlobalBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[153] = true;
	}

	public override void Update(int type, Player player, ref int buffIndex)
	{
		if (type == 153)
		{
			player.GetThoriumPlayer().shadowFlamed = true;
		}
	}
}
