using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using FargowiltasSouls.Core.Toggler.Content;
using Terraria.ModLoader;

namespace SOTSBardHealer.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class SubspaceBootsDash : AccessoryEffect
{
	public override Header ToggleHeader => (Header)(object)Header.GetHeader<DeviEnergyHeader>();

	public override int ToggleItemType => ModLoader.GetMod("SOTS").Find<ModItem>("SubspaceBoosters").Type;
}
