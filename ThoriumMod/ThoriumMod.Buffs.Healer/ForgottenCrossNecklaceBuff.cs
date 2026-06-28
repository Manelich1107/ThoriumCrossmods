using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class ForgottenCrossNecklaceBuff : ModBuff
{
	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { ForgottenCrossNecklace.Defense });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		player.statDefense += ForgottenCrossNecklace.Defense;
		player.GetThoriumPlayer().mitigatePercentage += 0.1f;
	}
}
