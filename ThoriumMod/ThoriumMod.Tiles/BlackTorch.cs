using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "OnyxTorch" })]
public class BlackTorch : TorchTileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 199;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX < 66)
		{
			r = 0.3f;
			g = 0.25f;
			b = 0.5f;
		}
	}
}
