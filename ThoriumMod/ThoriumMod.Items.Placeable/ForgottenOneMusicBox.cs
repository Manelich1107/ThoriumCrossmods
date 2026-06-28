using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossForgottenOne;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "AbyssMusicBox" })]
public class ForgottenOneMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<ForgottenOne>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 10;
	}
}
