using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Gores;

public class CorpseBloomGore2 : CorpseBloomGore1
{
	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		base.OnSpawn(gore, source);
		gore.numFrames = 16;
	}
}
