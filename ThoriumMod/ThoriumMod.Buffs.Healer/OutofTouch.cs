using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class OutofTouch : ModBuff
{
	public static readonly int Effectiveness = 33;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { Effectiveness });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().debuffOutOfTouch = true;
	}
}
