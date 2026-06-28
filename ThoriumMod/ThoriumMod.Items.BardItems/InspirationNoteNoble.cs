using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Bard;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "MusicReplenishNoble" })]
public class InspirationNoteNoble : InspirationNote
{
	public override int HealInspirationAmount => 10;

	public override Color LightColor => Color.Orange;

	public override void SafeOnPickup(Player player)
	{
		player.AddBuff(ModContent.BuffType<AudioOverload>(), 300, true, false);
	}
}
