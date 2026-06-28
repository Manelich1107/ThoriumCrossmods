using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Biomes.Depths;

public class DepthsBiome : ModBiome
{
	public override ModWaterStyle WaterStyle => ((ModType)this).Mod.Find<ModWaterStyle>("AquaticDepthsWaterStyle");

	public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => ((ModType)this).Mod.Find<ModSurfaceBackgroundStyle>("AquaticDepthsSurfaceBgStyle");

	public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle => ((ModType)this).Mod.Find<ModUndergroundBackgroundStyle>("AquaticDepthsUgBgStyle");

	public override SceneEffectPriority Priority => (SceneEffectPriority)3;

	public override int Music => MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Aqua_Depths");

	public override int BiomeTorchItemType => ModContent.ItemType<DeeplightTorch>();

	public override int BiomeCampfireItemType => ModContent.ItemType<DeeplightCampfire>();

	public override string BestiaryIcon => ((ModBiome)this).BestiaryIcon;

	public override string BackgroundPath => ((ModBiome)this).BackgroundPath;

	public override Color? BackgroundColor => ((ModBiome)this).BackgroundColor;

	public override string MapBackground => ((ModBiome)this).BackgroundPath;

	public override bool IsBiomeActive(Player player)
	{
		return ThoriumWorld.AquaTiles > 700;
	}
}
