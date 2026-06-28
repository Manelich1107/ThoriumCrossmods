using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SpookyBardHealer.Buffs;

public class OrroBoroLeechCooldown : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}
}
