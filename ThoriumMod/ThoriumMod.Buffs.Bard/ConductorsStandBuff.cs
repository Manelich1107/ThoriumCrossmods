using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Bard;

public class ConductorsStandBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Sets.TimeLeftDoesNotDecrease[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardRangeBoost += 250;
		thoriumPlayer.bardBuffDurationX += 0.15f;
	}
}
