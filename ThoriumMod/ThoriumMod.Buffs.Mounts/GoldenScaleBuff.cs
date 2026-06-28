using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Mounts;

public class GoldenScaleBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.mount.SetMount(ModContent.MountType<GoldenScaleMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		player.GetThoriumPlayer().transformGoldenScale = true;
		player.GetThoriumPlayer().transformation = true;
		if (player.breath <= player.breathMax + 2)
		{
			player.breath = player.breathMax + 3;
		}
	}
}
