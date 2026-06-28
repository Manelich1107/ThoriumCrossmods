using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Depths;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "MarineRockMoss" })]
public class LeakyMossyMarineBlock : AquaticDepthsTileBase
{
	private int[] tilesToPlace;

	private HashSet<ushort> validReplaceableTiles;

	public int[] TilesToPlace
	{
		get
		{
			if (tilesToPlace == null)
			{
				tilesToPlace = new int[18]
				{
					ModContent.TileType<MarineGlowGrass1>(),
					ModContent.TileType<MarineGlowGrass2>(),
					ModContent.TileType<MarineKelp>(),
					ModContent.TileType<MarineGrass1>(),
					ModContent.TileType<MarineGrass1>(),
					ModContent.TileType<MarineGrass1>(),
					ModContent.TileType<MarineGrass2>(),
					ModContent.TileType<MarineGrass2>(),
					ModContent.TileType<MarineGrass2>(),
					ModContent.TileType<MarineGrass3>(),
					ModContent.TileType<MarineGrass3>(),
					ModContent.TileType<MossVine1>(),
					ModContent.TileType<MossVine1>(),
					ModContent.TileType<MossVine1>(),
					ModContent.TileType<MossVine2>(),
					ModContent.TileType<MossVine2>(),
					ModContent.TileType<MossGlowVine1>(),
					ModContent.TileType<MarineStalagmite4>()
				};
			}
			return tilesToPlace;
		}
	}

	public HashSet<ushort> ValidReplaceableTiles
	{
		get
		{
			if (validReplaceableTiles == null)
			{
				validReplaceableTiles = new HashSet<ushort>
				{
					(ushort)ModContent.TileType<MarineGrass1>(),
					(ushort)ModContent.TileType<MarineGrass2>(),
					(ushort)ModContent.TileType<MarineGrass3>(),
					(ushort)ModContent.TileType<MossVine1>(),
					(ushort)ModContent.TileType<MossVine2>(),
					(ushort)ModContent.TileType<MarineStalagmite4>()
				};
			}
			return validReplaceableTiles;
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
		((ModTile)this).AddMapEntry(new Color(104, 160, 165), (LocalizedText)null);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Depths.MossyMarineBlock>(), new int[1]);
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
		int choice = WorldGen.genRand.Next(regularTiles + 1);
		if (choice < regularTiles)
		{
			TryPlaceObject((ushort)TilesToPlace[choice], i, j, choice < 9);
		}
		else if (choice == regularTiles && Main.hardMode && Utils.NextBool(Main.rand, 5))
		{
			TryPlaceObject((ushort)ModContent.TileType<OceanCrystal>(), i, j, bottomAnchor: true);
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
				if ((((Tile)(ref tile)).HasTile && (!ValidReplaceableTiles.Contains(((Tile)(ref tile)).TileType) || type != (ushort)ModContent.TileType<OceanCrystal>())) || ((Tile)(ref tile)).LiquidAmount != byte.MaxValue || ((Tile)(ref tile)).LiquidType != 0)
				{
					return;
				}
			}
		}
		if (type == (ushort)ModContent.TileType<OceanCrystal>())
		{
			int radius = 30;
			if (Main.expertMode)
			{
				radius = 25;
			}
			if (TileHelper.SurroundingsContain(x, y, radius, (Tile t) => ((Tile)(ref t)).TileType == ModContent.TileType<OceanCrystal>(), 1, 2, 2))
			{
				return;
			}
		}
		WorldGen.PlaceObject(i, j, (int)type, true, 0, 0, -1, -1);
		if (Main.netMode == 2)
		{
			NetMessage.SendObjectPlacement(-1, i, j, (int)type, 0, 0, -1, -1);
		}
	}
}
