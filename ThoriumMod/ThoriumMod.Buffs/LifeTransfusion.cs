using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class LifeTransfusion : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.lifeRegen = 0;
	}
}
