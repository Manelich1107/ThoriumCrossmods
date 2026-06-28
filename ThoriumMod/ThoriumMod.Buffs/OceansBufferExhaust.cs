using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class OceansBufferExhaust : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
	}
}
