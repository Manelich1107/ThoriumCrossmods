using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class NinjaBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Sets.TimeLeftDoesNotDecrease[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.ThrownVelocity += 0.2f;
		player.GetCritChance(DamageClass.Throwing) += 10f;
		player.GetAttackSpeed(DamageClass.Throwing) += 0.1f;
	}
}
