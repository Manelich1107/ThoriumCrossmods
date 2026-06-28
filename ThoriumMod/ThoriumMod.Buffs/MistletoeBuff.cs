using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class MistletoeBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.lifeRegenTime += 1f;
		player.lifeRegen++;
		player.manaRegenBonus++;
		player.manaRegenDelayBonus += 1f;
		player.GetThoriumPlayer().inspirationRegenBonus += 0.02f;
	}
}
