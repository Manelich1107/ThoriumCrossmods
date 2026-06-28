using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Thrower;

public class ThrowingSpeed : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetAttackSpeed(DamageClass.Throwing) += 0.15f;
	}
}
