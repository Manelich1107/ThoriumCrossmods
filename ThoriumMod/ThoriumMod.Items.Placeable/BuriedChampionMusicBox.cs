using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossBuriedChampion;

namespace ThoriumMod.Items.Placeable;

public class BuriedChampionMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<BuriedChampion>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 8;
	}
}
