using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossThePrimordials;

namespace ThoriumMod.Effects;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ThoriumEffectsSystem : ModSystem
{
	public override void OnModLoad()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		((EffectManager<Filter>)(object)Filters.Scene)["ThoriumMod:DreamEater"] = new Filter(((ScreenShaderData)new DEScreenShaderData("FilterMiniTower")).UseColor(0f, 0f, 0f).UseOpacity(0f), (EffectPriority)4);
		((EffectManager<CustomSky>)(object)SkyManager.Instance)["ThoriumMod:DreamEater"] = (CustomSky)(object)new DESky();
	}
}
