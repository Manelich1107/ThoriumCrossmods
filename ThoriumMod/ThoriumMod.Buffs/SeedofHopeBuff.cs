using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class SeedofHopeBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.moveSpeed += 0.15f;
		player.GetThoriumPlayer().lifeRecovery++;
	}
}
