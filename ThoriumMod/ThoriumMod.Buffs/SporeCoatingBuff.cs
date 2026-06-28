using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

[LegacyName(new string[] { "SporeCoating" })]
public class SporeCoatingBuff : CoatingBuffBase
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().sporeCoat = true;
	}
}
