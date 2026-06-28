using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

[LegacyName(new string[] { "ExplosionCoating" })]
public class ExplosiveCoatingBuff : CoatingBuffBase
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().explodeCoat = true;
	}
}
