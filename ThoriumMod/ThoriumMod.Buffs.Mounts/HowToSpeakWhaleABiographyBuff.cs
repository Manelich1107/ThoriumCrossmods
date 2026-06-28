using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Buffs.Mounts;

public class HowToSpeakWhaleABiographyBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.mount.SetMount(ModContent.MountType<HowToSpeakWhaleABiographyMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		if (player.breath <= player.breathMax + 2)
		{
			player.breath = player.breathMax + 3;
		}
	}
}
