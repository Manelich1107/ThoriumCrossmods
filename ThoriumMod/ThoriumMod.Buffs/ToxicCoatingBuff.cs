using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

[LegacyName(new string[] { "ToxicCoating" })]
public class ToxicCoatingBuff : CoatingBuffBase
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().toxicCoat = true;
	}
}
