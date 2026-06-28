using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class PearlPikeBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.moveSpeed += 0.1f;
		player.runAcceleration += 0.08f;
		player.jumpSpeedBoost += 0.3f;
	}
}
