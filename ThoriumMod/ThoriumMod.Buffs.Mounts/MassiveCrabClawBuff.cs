using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Buffs.Mounts;

public class MassiveCrabClawBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.mount.SetMount(ModContent.MountType<MassiveCrabClawMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		player.waterWalk = true;
		player.ignoreWater = true;
		player.noFallDmg = true;
	}
}
