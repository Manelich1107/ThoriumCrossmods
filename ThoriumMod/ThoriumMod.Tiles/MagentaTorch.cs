using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "OpalTorch" })]
public class MagentaTorch : TorchTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 205;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX < 66)
		{
			r = 0.9f;
			g = 0.1f;
			b = 0.6f;
		}
	}
}
