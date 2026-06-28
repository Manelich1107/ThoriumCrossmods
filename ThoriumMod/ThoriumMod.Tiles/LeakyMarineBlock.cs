using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "MarineRock" })]
public class LeakyMarineBlock : AquaticDepthsTileBase
{
	private int[] tilesToPlace;

	public int[] TilesToPlace
	{
		get
		{
			if (tilesToPlace == null)
			{
				tilesToPlace = new int[11]
				{
					ModContent.TileType<MarineBoulder1>(),
					ModContent.TileType<MarineBoulder2>(),
					ModContent.TileType<MarineBoulder3>(),
					ModContent.TileType<MarineStalagmite1>(),
					ModContent.TileType<MarineStalagmite1>(),
					ModContent.TileType<MarineStalagmite2>(),
					ModContent.TileType<MarineStalagmite2>(),
					ModContent.TileType<MarineStalagmite3>(),
					ModContent.TileType<MarineStalagmite5>(),
					ModContent.TileType<MarineTite1>(),
					ModContent.TileType<MarineTite2>()
				};
			}
			return tilesToPlace;
		}
	}

	public override void SafeSetStaticDefaults()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileBlendAll[((ModBlockType)this).Type] = true;
		((ModTile)this).MineResist = 0.8f;
		((ModTile)this).MinPick = 65;
		((ModBlockType)this).DustType = 37;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(104, 138, 165), (LocalizedText)null);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<MarineBlock>(), new int[1]);
	}

	public override bool CanExplode(int i, int j)
	{
		return Main.hardMode;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}

	public override void SafeRandomUpdate(int i, int j)
	{
		int regularTiles = TilesToPlace.Length;
		int choice = WorldGen.genRand.Next(regularTiles + 5);
		if (choice < regularTiles)
		{
			TryPlaceObject((ushort)TilesToPlace[choice], i, j, choice < 3);
		}
		else if (choice <= regularTiles + 1)
		{
			TryPlaceObject((ushort)ModContent.TileType<MarineBubbleGeyser>(), i, j, bottomAnchor: true);
		}
	}

	private void TryPlaceObject(ushort type, int i, int j, bool bottomAnchor)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		j += ((!bottomAnchor) ? 1 : (-1));
		if (!WorldGen.InWorld(i, j, 5))
		{
			return;
		}
		int x = i;
		int y = j;
		int width = 1;
		int height = 1;
		TileObjectData tileData = TileObjectData.GetTileData((int)type, 0, 0);
		if (tileData != null)
		{
			x = i - tileData.Origin.X;
			y = j - tileData.Origin.Y;
			width = tileData.Width;
			height = tileData.Height;
		}
		for (int k = x; k < x + width; k++)
		{
			for (int l = y; l < y + height; l++)
			{
				Tile tile = Framing.GetTileSafely(k, l);
				if (((Tile)(ref tile)).HasTile || ((Tile)(ref tile)).LiquidAmount != byte.MaxValue || ((Tile)(ref tile)).LiquidType != 0)
				{
					return;
				}
			}
		}
		if (type == ModContent.TileType<MarineBubbleGeyser>())
		{
			MarineBubbleGeyser.PlaceGeyser(i, j);
			return;
		}
		WorldGen.PlaceObject(i, j, (int)type, true, 0, 0, -1, -1);
		if (Main.netMode == 2)
		{
			NetMessage.SendObjectPlacement(-1, i, j, (int)type, 0, 0, -1, -1);
		}
	}
}
