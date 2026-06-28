using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Bard;

public class CreativityPotionBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().bardDropPotion++;
	}
}
