using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;

namespace ThoriumMod.Tiles;

public class DeeplightTorch : TorchTileBase
{
	public override bool IsWaterTorch => true;

	public override void SafeSetStaticDefaults()
	{
		((ModBlockType)this).DustType = 88;
	}

	public override float GetTorchLuck(Player player)
	{
		if (player.ZoneShimmer || !player.InModBiome<DepthsBiome>())
		{
			return -1f;
		}
		return 1f;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX < 66)
		{
			r = 0.7f;
			g = 0.85f;
			b = 1f;
		}
	}
}
