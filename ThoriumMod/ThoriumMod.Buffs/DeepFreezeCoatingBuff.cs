using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

[LegacyName(new string[] { "FrostCoating" })]
public class DeepFreezeCoatingBuff : CoatingBuffBase
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().deepFreezeCoat = true;
	}
}
