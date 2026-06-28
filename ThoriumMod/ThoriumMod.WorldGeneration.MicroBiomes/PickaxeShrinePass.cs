using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ThoriumMod.Tiles;

namespace ThoriumMod.WorldGeneration.MicroBiomes;

public class PickaxeShrinePass : GenPass
{
	private readonly Mod mod;

	private const int Width = 11;

	private const int Height = 11;

	public PickaxeShrinePass(Mod ourmod)
		: base(ourmod.DisplayName + ": Pickaxe Shrine", 1.0)
	{
		mod = ourmod;
	}

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = mod.DisplayName + ": " + ((object)WorldGenerationSystem.ShrinesAndLootText).ToString();
		int minX = 50;
		int minY = (int)GenVars.rockLayer;
		int maxX = Main.maxTilesX - 50 - 11;
		int maxY = Main.maxTilesY - 200 - 11;
		int shrineAmount = 1 + (int)((float)((maxX - minX) * (maxY - minY)) * 7E-06f);
		int shrinesGen = 0;
		int genAttempts = 0;
		List<Vector2> shrines = new List<Vector2>();
		Rectangle area = default(Rectangle);
		while (shrinesGen < shrineAmount)
		{
			genAttempts++;
			int tileX = WorldGen.genRand.Next(minX, maxX);
			int tileY = WorldGen.genRand.Next(minY, maxY);
			((Rectangle)(ref area))._002Ector(tileX, tileY, 11, 11);
			Vector2 pos = new Vector2((float)(tileX + 5), (float)(tileY + 11 - 6));
			if (GenVars.structures.CanPlace(area, 2) && !shrines.Any(delegate(Vector2 vec)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				Vector2 val = vec - pos;
				return ((Vector2)(ref val)).LengthSquared() < 100f;
			}) && GeneratePickaxeShrine(tileX, tileY))
			{
				shrines.Add(pos);
				GenVars.structures.AddProtectedStructure(area, 2);
			}
			else if (genAttempts <= 100)
			{
				continue;
			}
			shrinesGen++;
			progress.Set((double)((float)shrinesGen / (float)shrineAmount));
			genAttempts = 0;
		}
	}

	public static bool GeneratePickaxeShrine(int tileX, int tileY)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> Bad_Walls = new HashSet<int> { 178, 180, 80, 62, 86, 87, 223, 187, 216 };
		HashSet<int> Bad_Tiles = new HashSet<int> { 5, 124, 321, 314, 71, 72, 190 };
		Tile tile;
		for (int i = tileX - 2; i < tileX + 11 + 2; i++)
		{
			for (int j = tileY - 2; j < tileY + 11 + 2; j++)
			{
				tile = Framing.GetTileSafely(i, j);
				bool specialGrasses = Sets.GrassSpecial[((Tile)(ref tile)).TileType];
				if (WorldGen.notTheBees)
				{
					specialGrasses = false;
				}
				if (Main.wallHouse[((Tile)(ref tile)).WallType] || Sets.Corrupt[((Tile)(ref tile)).WallType] || Sets.Crimson[((Tile)(ref tile)).WallType] || Main.wallDungeon[((Tile)(ref tile)).WallType] || Bad_Walls.Contains(((Tile)(ref tile)).WallType) || (((Tile)(ref tile)).HasTile && ((Main.tileSolid[((Tile)(ref tile)).TileType] && (Sets.Corrupt[((Tile)(ref tile)).TileType] || Sets.Crimson[((Tile)(ref tile)).TileType] || Sets.IcesSlush[((Tile)(ref tile)).TileType] || Sets.Falling[((Tile)(ref tile)).TileType] || specialGrasses)) || !Sets.GeneralPlacementTiles[((Tile)(ref tile)).TileType] || Bad_Tiles.Contains(((Tile)(ref tile)).TileType) || !WorldGen.CanKillTile(i, j))))
				{
					return false;
				}
			}
		}
		for (int k = tileX; k < tileX + 11; k++)
		{
			for (int l = tileY + 11 - 3; l < tileY + 11; l++)
			{
				tile = Framing.GetTileSafely(k, l);
				if (!((Tile)(ref tile)).HasUnactuatedTile || !Main.tileSolid[((Tile)(ref tile)).TileType] || Main.tileSolidTop[((Tile)(ref tile)).TileType])
				{
					return false;
				}
			}
		}
		for (int m = 0; m < 11; m++)
		{
			for (int n = 0; n < 11; n++)
			{
				if ((n > 1 && n < 8) || (n == 1 && m > 0 && m < 10) || (n == 0 && m > 1 && m < 9))
				{
					WorldGen.KillTile(tileX + m, tileY + n, false, false, false);
				}
				if ((n == 7 && m > 1 && m < 9) || (n == 6 && m > 2 && m < 8))
				{
					tile = ((Tilemap)(ref Main.tile))[tileX + m, tileY + n];
					((Tile)(ref tile)).Clear((TileDataType)1);
					((Tile)(ref tile)).HasTile = true;
					((Tile)(ref tile)).TileType = (ushort)((n == 7 && m > 2 && m < 8) ? 1 : 179);
				}
			}
		}
		Tile slopeTile = ((Tilemap)(ref Main.tile))[tileX, tileY + 1];
		if (((Tile)(ref slopeTile)).HasTile)
		{
			((Tile)(ref slopeTile)).Slope = (SlopeType)3;
		}
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 1, tileY];
		if (((Tile)(ref slopeTile)).HasTile)
		{
			((Tile)(ref slopeTile)).Slope = (SlopeType)3;
		}
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 11 - 1, tileY + 1];
		if (((Tile)(ref slopeTile)).HasTile)
		{
			((Tile)(ref slopeTile)).Slope = (SlopeType)4;
		}
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 11 - 2, tileY];
		if (((Tile)(ref slopeTile)).HasTile)
		{
			((Tile)(ref slopeTile)).Slope = (SlopeType)4;
		}
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 2, tileY + 11 - 4];
		((Tile)(ref slopeTile)).Slope = (SlopeType)2;
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 3, tileY + 11 - 5];
		((Tile)(ref slopeTile)).Slope = (SlopeType)2;
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 11 - 3, tileY + 11 - 4];
		((Tile)(ref slopeTile)).Slope = (SlopeType)1;
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 11 - 4, tileY + 11 - 5];
		((Tile)(ref slopeTile)).Slope = (SlopeType)1;
		if (Utils.NextBool(WorldGen.genRand, 4))
		{
			WorldGen.Place3x2(tileX + 5, tileY + 11 - 6, (ushort)ModContent.TileType<PickaxeShrine>(), 0);
		}
		else
		{
			WorldGen.Place3x2(tileX + 5, tileY + 11 - 6, (ushort)186, 14);
		}
		return true;
	}
}
