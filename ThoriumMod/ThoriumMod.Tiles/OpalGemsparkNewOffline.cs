using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class OpalGemsparkNewOffline : OpalGemsparkBase
{
	public override bool Offline => true;

	public override int OtherType => ModContent.TileType<OpalGemsparkNew>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).AddMapEntry(new Color(190, 155, 175), (LocalizedText)null);
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Framing.SelfFrame8Way(i, j, ((Tilemap)(ref Main.tile))[i, j], resetFrame);
		return false;
	}

	public override void HitWire(int i, int j)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(i, j);
		if (!((Tile)(ref tile)).HasActuator)
		{
			((Tile)(ref tile)).TileType = (ushort)ModContent.TileType<OpalGemsparkNew>();
			WorldGen.SquareTileFrame(i, j, true);
			NetMessage.SendTileSquare(-1, i, j, 1, (TileChangeType)0);
		}
	}
}
