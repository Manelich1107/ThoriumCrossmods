using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class RapierBuff : ModBuff
{
	public static readonly int DamageReduction = 10;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { DamageReduction });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().thoriumEndurance += (float)DamageReduction / 100f;
	}
}
