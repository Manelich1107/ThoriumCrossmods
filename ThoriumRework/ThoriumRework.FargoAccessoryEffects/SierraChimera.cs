using FargowiltasSouls.Core.Toggler.Content;
using Terraria.ModLoader;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class SierraChimera : MasoHeader
{
	public override int Item => ModContent.ItemType<global::ThoriumRework.Items.SierraChimera>();

	public override float Priority => 1.2f;
}
