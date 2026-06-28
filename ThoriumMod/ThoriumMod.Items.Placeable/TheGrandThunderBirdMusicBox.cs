using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossTheGrandThunderBird;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "ThunderBirdMusicBox" })]
public class TheGrandThunderBirdMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<TheGrandThunderBird>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 0;
	}
}
