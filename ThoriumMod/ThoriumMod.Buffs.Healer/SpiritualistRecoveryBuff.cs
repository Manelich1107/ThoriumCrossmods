using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Healer;

public class SpiritualistRecoveryBuff : ModBuff
{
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
		player.lifeRegen += 15;
		player.lifeRegenTime += 5f;
	}
}
