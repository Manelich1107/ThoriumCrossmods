using System;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Buffs.Mounts;

public class BathtubCartBuff : MinecartBuffBase
{
	public override LocalizedText Description => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Description", (Func<string>)null);

	public override int MountType => ModContent.MountType<BathtubCartMount>();
}
