using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossLich;

namespace ThoriumMod.Buffs;

public class PhylacteryBuff : ModBuff
{
	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { Phylactery.HealAmountPercent });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}
}
