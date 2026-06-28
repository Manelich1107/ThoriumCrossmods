using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.PlayerLayers;

public class InstrumentFrontLayer : InstrumentLayerBase
{
	public override bool Front => true;

	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.FrontAccFront);
	}
}
