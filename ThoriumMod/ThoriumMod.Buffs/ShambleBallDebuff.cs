using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class ShambleBallDebuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}
}
