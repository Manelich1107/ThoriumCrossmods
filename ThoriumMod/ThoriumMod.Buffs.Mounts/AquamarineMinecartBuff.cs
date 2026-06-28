using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Buffs.Mounts;

public class AquamarineMinecartBuff : MinecartBuffBase
{
	public override int MountType => ModContent.MountType<AquamarineMinecartMount>();
}
