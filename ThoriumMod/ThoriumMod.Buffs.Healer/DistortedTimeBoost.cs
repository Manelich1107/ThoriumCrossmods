using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Healer;

public class DistortedTimeBoost : ModBuff
{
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
		player.moveSpeed += 0.2f;
		player.maxRunSpeed += 2f;
		player.GetAttackSpeed(DamageClass.Generic) += 0.15f;
	}
}
