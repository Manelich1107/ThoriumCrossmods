using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossFallenBeholder;

namespace ThoriumMod.Items.Placeable;

public class FallenBeholderMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<FallenBeholder>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 3;
	}
}
