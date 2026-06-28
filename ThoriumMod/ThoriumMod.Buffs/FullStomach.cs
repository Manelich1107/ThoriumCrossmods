using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class FullStomach : ModBuff
{
	public override void SetStaticDefaults()
	{
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().fullStomach = true;
	}
}
