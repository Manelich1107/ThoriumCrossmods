using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "EnergyStormMusicBox" })]
public class GraniteEnergyStormMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<GraniteEnergyStorm>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 7;
	}
}
