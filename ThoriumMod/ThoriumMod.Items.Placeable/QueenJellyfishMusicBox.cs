using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossQueenJellyfish;

namespace ThoriumMod.Items.Placeable;

public class QueenJellyfishMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModNPC)ModContent.GetInstance<QueenJellyfish>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 13;
	}
}
