using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class NullZoneBuff : ModBuff
{
	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { NullZoneStaff.ProjectileDamageReduction });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().nullEffect = true;
	}
}
