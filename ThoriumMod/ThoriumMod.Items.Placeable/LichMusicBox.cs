using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossLich;

namespace ThoriumMod.Items.Placeable;

public class LichMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<Lich>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 11;
	}
}
