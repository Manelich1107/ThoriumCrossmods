using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossViscount;

namespace ThoriumMod.Items.Placeable;

public class ViscountMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<Viscount>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 1;
	}
}
