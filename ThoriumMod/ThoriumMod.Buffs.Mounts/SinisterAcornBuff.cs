using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Mounts;

public class SinisterAcornBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.mount.SetMount(ModContent.MountType<SinisterAcornMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		player.GetThoriumPlayer().transformSinisterAcorn = true;
		player.GetThoriumPlayer().transformation = true;
	}
}
