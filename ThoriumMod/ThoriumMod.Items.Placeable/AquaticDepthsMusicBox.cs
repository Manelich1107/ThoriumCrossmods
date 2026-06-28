using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "DepthsMusicBox" })]
public class AquaticDepthsMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { ((ModBiome)ModContent.GetInstance<DepthsBiome>()).DisplayName });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 5;
	}
}
