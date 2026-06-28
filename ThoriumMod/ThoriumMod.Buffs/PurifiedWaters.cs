using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class PurifiedWaters : ModBuff
{
	public override void SetStaticDefaults()
	{
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		if (player.breath <= player.breathMax + 2)
		{
			player.breath = player.breathMax + 3;
		}
	}
}
