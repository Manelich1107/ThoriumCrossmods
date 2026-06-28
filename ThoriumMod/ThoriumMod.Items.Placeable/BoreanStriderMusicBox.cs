using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossBoreanStrider;

namespace ThoriumMod.Items.Placeable;

public class BoreanStriderMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<BoreanStrider>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 2;
	}
}
