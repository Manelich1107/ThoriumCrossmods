using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class AbyssalShadowBuff : ModBuff
{
	public static LocalizedText CommonDisplayNameText { get; private set; }

	public static LocalizedText CommonDescriptionText { get; private set; }

	public override LocalizedText DisplayName => CommonDisplayNameText;

	public override LocalizedText Description => CommonDescriptionText;

	public override void SetStaticDefaults()
	{
		string category = ((ModBuff)this).LocalizationCategory + ".AbyssalShadowBuff.";
		if (CommonDisplayNameText == null)
		{
			CommonDisplayNameText = ((ModType)this).Mod.GetLocalization(category + "CommonDisplayName", (Func<string>)null);
		}
		if (CommonDescriptionText == null)
		{
			CommonDescriptionText = ((ModType)this).Mod.GetLocalization(category + "CommonDescription", (Func<string>)null);
		}
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}
}
