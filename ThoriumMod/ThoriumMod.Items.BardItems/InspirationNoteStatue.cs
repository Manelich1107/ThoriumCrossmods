using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "MusicReplenish3" })]
public class InspirationNoteStatue : InspirationNote
{
	public override int HealInspirationAmount => 3;

	public override Color LightColor => Color.Cyan;
}
