using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Buffs.Mounts;

public class OpalMinecartBuff : MinecartBuffBase
{
	public override int MountType => ModContent.MountType<OpalMinecartMount>();
}
