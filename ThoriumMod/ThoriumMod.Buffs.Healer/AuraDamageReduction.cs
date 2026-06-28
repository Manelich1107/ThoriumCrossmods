using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class AuraDamageReduction : ModBuff
{
	public static readonly int DamageReduction = 12;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { DamageReduction });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().thoriumEndurance += (float)DamageReduction / 100f;
		player.GetThoriumPlayer().mitigatePercentage += (float)DamageReduction / 100f;
	}
}
