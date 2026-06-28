using FargowiltasSouls.Core.Toggler.Content;
using Terraria.ModLoader;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class CrystallizedFinality : MasoHeader
{
	public override int Item => ModContent.ItemType<global::ThoriumRework.Items.CrystallizedFinality>();

	public override float Priority => 1.7f;
}
