using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Healer;

public class LifeRecovery : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}
}
