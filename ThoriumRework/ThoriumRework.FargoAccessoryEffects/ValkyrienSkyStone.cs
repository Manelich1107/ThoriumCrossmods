using FargowiltasSouls.Core.Toggler.Content;
using Terraria.ModLoader;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class ValkyrienSkyStone : MasoHeader
{
	public override int Item => ModContent.ItemType<global::ThoriumRework.Items.ValkyrienSkyStone>();

	public override float Priority => 1.5f;
}
