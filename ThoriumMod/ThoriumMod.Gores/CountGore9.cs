using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Gores;

public class CountGore9 : LeafGoreBase
{
	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		base.OnSpawn(gore, source);
		gore.numFrames = 16;
	}
}
