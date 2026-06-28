using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

[LegacyName(new string[] { "GorganCoating" })]
public class GorgonCoatingBuff : CoatingBuffBase
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().gorgonCoat = true;
	}
}
