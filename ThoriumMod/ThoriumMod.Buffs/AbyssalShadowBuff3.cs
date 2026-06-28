using System;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class AbyssalShadowBuff3 : AbyssalShadowBuff
{
	public override LocalizedText Description => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Description", (Func<string>)null);
}
