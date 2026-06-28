using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class FlawlessChrysalisDebuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}
}
