using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using FargowiltasSouls.Core.Toggler.Content;
using Terraria.ModLoader;

namespace SOTSBardHealer.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class GildedBladeWingsFlight : AccessoryEffect
{
	public override Header ToggleHeader => (Header)(object)Header.GetHeader<FlightMasteryHeader>();

	public override int ToggleItemType => ModLoader.GetMod("SOTS").Find<ModItem>("GildedBladeWings").Type;
}
