using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class QuickRecovery : ModBuff
{
	public static readonly int LifeRecoveryRate = 20;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { LifeRecoveryRate });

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
		int reduction = (int)(60f * ((float)LifeRecoveryRate / 100f));
		player.GetThoriumPlayer().lifeRecoveryIntervalReduction += reduction;
	}
}
