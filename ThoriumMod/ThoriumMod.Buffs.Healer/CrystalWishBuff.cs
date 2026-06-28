using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class CrystalWishBuff : ModBuff
{
	public static readonly int DamageReduction = 10;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { DamageReduction });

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
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
		thoriumPlayer.mitigatePercentage += (float)DamageReduction / 100f;
	}
}
