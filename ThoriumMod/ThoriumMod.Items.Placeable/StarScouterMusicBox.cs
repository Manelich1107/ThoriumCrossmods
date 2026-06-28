using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossStarScouter;

namespace ThoriumMod.Items.Placeable;

public class StarScouterMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<StarScouter>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 9;
	}
}
