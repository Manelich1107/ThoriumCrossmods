using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossThePrimordials;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "PrimordialsMusicBox" })]
public class ThePrimordialsMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { DreamEater.ThePrimordialsText });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.placeStyle = 4;
	}
}
