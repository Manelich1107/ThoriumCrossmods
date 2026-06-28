using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Buffs.Mounts;

public class TomeoftheVoidGazersChariotBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.mount.SetMount(ModContent.MountType<TomeoftheVoidGazersChariotMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		player.noFallDmg = true;
	}
}
