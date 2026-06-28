using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class FurnitureToilet : FurnitureChair
{
	public override void SafeSetStaticDefaults()
	{
		((ModTile)this).AdjTiles = new int[1] { 497 };
	}

	public override LocalizedText GetMapEntryName()
	{
		return Language.GetText("MapObject.Toilet");
	}

	public override void SafeModifySittingTargetInfo(int i, int j, ref TileRestingInfo info)
	{
		info.ExtraInfo.IsAToilet = true;
	}

	public override void HitWire(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int spawnY = j - ((Tile)(ref tile)).TileFrameY % 38 / 18;
		Wiring.SkipWire(i, spawnY);
		Wiring.SkipWire(i, spawnY + 1);
		if (Wiring.CheckMech(i, spawnY, 60))
		{
			Projectile.NewProjectile(Wiring.GetProjectileSource(i, spawnY), (float)(i * 16 + 8), (float)(spawnY * 16 + 12), 0f, 0f, 733, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
