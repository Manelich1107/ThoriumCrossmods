using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;
using ThoriumMod.Tiles;

namespace ThoriumMod.WorldGeneration.Graveyard;

public class GraveyardPass : GenPass
{
	public const int TotalAltarWidthRequired = 15;

	public const int MinPHeight = 9;

	public const int MaxPHeight = 13;

	public const int MinPWidth = 14;

	public const int MaxPWidth = 18;

	private readonly Mod mod;

	public GraveyardPass(Mod ourmod)
		: base(ourmod.DisplayName + ": Graveyard", 1.0)
	{
		mod = ourmod;
	}

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = mod.DisplayName + ": " + ((object)WorldGenerationSystem.GraveyardText).ToString();
		GenerateSolidSurfaceBuffer((int)GenVars.worldSurfaceLow, Main.maxTilesY, out var surfaceY);
		int side = Utils.ToDirectionInt(Main.dungeonX > Main.maxTilesX / 2);
		if (!GetInitialScanRange(side, out var scanStartX, out var scanEndX))
		{
			side = Utils.ToDirectionInt(Utils.NextBool(WorldGen.genRand));
			GetFallbackScanRange(side, hasDungeon: false, out scanStartX, out scanEndX);
		}
		if (!GetRangeForBiome(scanStartX, scanEndX, 60, 170, side, in surfaceY, out var startX, out var endX, out var altarX))
		{
			progress.Set(0.30000001192092896);
			GetFallbackScanRange(side, hasDungeon: true, out scanStartX, out scanEndX);
			side *= -1;
			if (!GetRangeForBiome(scanStartX, scanEndX, 40, 170, side, in surfaceY, out startX, out endX, out altarX))
			{
				if (altarX != -1)
				{
					GenerateFullAltar(altarX, ref surfaceY);
				}
				return;
			}
		}
		progress.Set(0.8999999761581421);
		List<PlatformData> platforms = new List<PlatformData>();
		WorldGenerationSystem.GraveyardBounds = GenerateFullGraveyard(WorldGen.genRand, platforms, ref surfaceY, startX, endX, altarX);
	}

	public static bool GetInitialScanRange(int side, out int startX, out int endX)
	{
		startX = -1;
		endX = -1;
		if (Main.dungeonX <= 0)
		{
			return false;
		}
		if (side == 1)
		{
			startX = Main.dungeonX;
			endX = Main.maxTilesX;
		}
		else
		{
			startX = 0;
			endX = Main.dungeonX;
		}
		return true;
	}

	public static void GetFallbackScanRange(int side, bool hasDungeon, out int startX, out int endX)
	{
		float percentile = 0.25f;
		if (Main.remixWorld)
		{
			percentile = 0.1f;
		}
		if (side == 1)
		{
			startX = (int)((float)Main.maxTilesX * (0.5f + percentile / 2f));
			endX = (hasDungeon ? Main.dungeonX : (Main.maxTilesX - 1));
		}
		else
		{
			startX = ((!hasDungeon) ? 1 : Main.dungeonX);
			endX = (int)((float)Main.maxTilesX * (0.5f - percentile / 2f));
		}
	}

	/// <summary>
	/// Returns an array of <see cref="F:Terraria.Main.maxTilesX" /> length mapping the highest solid tile inbetween <paramref name="startY" /> and <paramref name="endY" />.
	/// <br />Resulting y can be "above" startY if it detects a non-surface tile (will scan upwards to find it)
	/// <br />If no surface was detected for a given x, the element will be -1
	/// </summary>
	public static void GenerateSolidSurfaceBuffer(int startY, int endY, out int[] surfaceY, int startX = -1, int endX = -1)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		surfaceY = new int[Main.maxTilesX];
		for (int x = 0; x < Main.maxTilesX; x++)
		{
			surfaceY[x] = -1;
		}
		startX = ((startX != -1) ? startX : 0);
		endX = ((endX == -1) ? Main.maxTilesX : endX);
		for (int i = startX; i < endX; i++)
		{
			bool solidTileWithoutNonSolidAbove = false;
			for (int y = startY; y < endY; y++)
			{
				Tile tile = ((Tilemap)(ref Main.tile))[i, y];
				if (!((Tile)(ref tile)).HasTile || !WorldGen.SolidOrSlopedTile(tile))
				{
					continue;
				}
				surfaceY[i] = y;
				if (WorldGen.InWorld(i, y - 1, 0))
				{
					Tile tileAbove = ((Tilemap)(ref Main.tile))[i, y - 1];
					if (((Tile)(ref tileAbove)).HasTile && WorldGen.SolidOrSlopedTile(tile))
					{
						solidTileWithoutNonSolidAbove = true;
					}
				}
				break;
			}
			if (!solidTileWithoutNonSolidAbove)
			{
				continue;
			}
			for (int y2 = surfaceY[i] - 1; y2 > 0; y2--)
			{
				if (WorldGen.InWorld(i, y2, 0))
				{
					Tile tile2 = ((Tilemap)(ref Main.tile))[i, y2];
					if (!((Tile)(ref tile2)).HasTile || !WorldGen.SolidOrSlopedTile(tile2))
					{
						break;
					}
					surfaceY[i] = y2;
				}
			}
		}
	}

	/// <summary>
	/// Scans the entire surface between <paramref name="scanStartX" /> and <paramref name="scanEndX" /> to find a range for the biome to generate in.
	/// <br />Returns true if a range was found, setting <paramref name="startX" /> and <paramref name="endX" />. <paramref name="altarX" /> may still be set even if the method returns false!
	/// </summary>
	public static bool GetRangeForBiome(int scanStartX, int scanEndX, int rangeMin, int rangeMax, int iterationDir, in int[] surfaceY, out int startX, out int endX, out int altarX)
	{
		startX = -1;
		endX = -1;
		altarX = -1;
		bool found = false;
		for (int range = rangeMax; range > rangeMin; range -= 5)
		{
			for (int i = 0; i < scanEndX - scanStartX - range; i++)
			{
				int shiftScanStartX = scanStartX;
				int shiftScanEndX = scanEndX;
				if (iterationDir == 1)
				{
					shiftScanStartX += i;
				}
				else
				{
					shiftScanEndX -= i;
				}
				if (IsRangeSuitableForBiome(shiftScanStartX, shiftScanEndX, range, iterationDir, in surfaceY, out var scanX, ref altarX))
				{
					int oneSide = scanX;
					int otherSide = Utils.Clamp<int>(scanX - iterationDir * range, shiftScanStartX, shiftScanEndX);
					startX = Math.Min(oneSide, otherSide);
					endX = Math.Max(oneSide, otherSide);
					found = true;
					break;
				}
			}
			if (found)
			{
				break;
			}
		}
		return found;
	}

	/// <summary>
	/// Checks that the surface between <paramref name="scanStartX" /> and <paramref name="scanEndX" /> given is suitable for the biome within the <paramref name="range" /> interval
	/// <br />Returns true if the range is suitable, setting <paramref name="scanX" />. <paramref name="altarX" /> may still be set even if the method returns false!
	/// </summary>
	public static bool IsRangeSuitableForBiome(int scanStartX, int scanEndX, int range, int iterationDir, in int[] surfaceY, out int scanX, ref int altarX)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		int thisAltarX = -1;
		scanX = -1;
		Queue<bool> suitableTile = new Queue<bool>();
		Queue<int> tileHeight = new Queue<int>();
		Queue<bool> suitableAltarTile = new Queue<bool>();
		Queue<int> altarHeightDiffWindow = new Queue<int>();
		int smallestAltarHeightDiff = int.MaxValue;
		int suitableTileCutoff = Math.Max(15, (int)(0.75f * (float)range));
		int heightDiffCutoffTotal = 30;
		int heightDiffCutoffSingle = 20;
		int maxSuitableTiles = 0;
		bool enoughSuitableTiles = false;
		int altarBufferTotal = 28;
		int altarBufferFar = 0;
		int altarBufferClose = 0;
		if (iterationDir == -1)
		{
			int value = scanStartX;
			scanStartX = Math.Clamp(scanEndX, 0, Main.maxTilesX);
			scanEndX = Math.Clamp(value, 0, Main.maxTilesX);
		}
		for (int x = scanStartX; (iterationDir == 1) ? (x < scanEndX) : (x > scanEndX); x += iterationDir)
		{
			enoughSuitableTiles = false;
			scanX = x;
			int y = surfaceY[x];
			if (y == -1)
			{
				break;
			}
			if (x <= 0 || x >= Main.maxTilesX - 1)
			{
				continue;
			}
			int heightDiff = Math.Abs(surfaceY[x - iterationDir] - y);
			altarHeightDiffWindow.Enqueue(heightDiff);
			if (heightDiff > heightDiffCutoffSingle)
			{
				return false;
			}
			if (altarHeightDiffWindow.Count >= 15)
			{
				bool suitableAltarRange = true;
				foreach (bool item in suitableAltarTile)
				{
					if (!item)
					{
						suitableAltarRange = false;
					}
				}
				if (suitableAltarRange && altarBufferClose >= altarBufferTotal)
				{
					int sum = 0;
					foreach (int diff in altarHeightDiffWindow)
					{
						sum += diff;
					}
					if (thisAltarX != -1)
					{
						altarBufferFar++;
					}
					if (sum <= smallestAltarHeightDiff)
					{
						if (sum < smallestAltarHeightDiff || thisAltarX == -1)
						{
							int altarXCandidate = x - iterationDir * 7;
							GetAltarAreas(altarXCandidate, in surfaceY, out var areaToClear, out var _);
							if (!WorldGen.gen || GenVars.structures.CanPlace(areaToClear, 0))
							{
								altarBufferFar = 0;
								thisAltarX = (altarX = altarXCandidate);
							}
						}
						smallestAltarHeightDiff = sum;
					}
				}
			}
			int suitableTiles = 0;
			foreach (bool item2 in suitableTile)
			{
				if (!item2)
				{
					continue;
				}
				suitableTiles++;
				if (suitableTiles > maxSuitableTiles)
				{
					maxSuitableTiles = suitableTiles;
				}
				if (suitableTiles >= suitableTileCutoff && thisAltarX != -1)
				{
					enoughSuitableTiles = true;
					if (altarBufferFar >= altarBufferTotal)
					{
						return true;
					}
				}
			}
			int min = int.MaxValue;
			int max = 0;
			foreach (int height in tileHeight)
			{
				if (height < min)
				{
					min = height;
				}
				if (height > max)
				{
					max = height;
				}
				if (max - min > heightDiffCutoffTotal)
				{
					return false;
				}
			}
			if (suitableAltarTile.Count > 15)
			{
				suitableAltarTile.Dequeue();
				altarHeightDiffWindow.Dequeue();
			}
			if (suitableTile.Count > range)
			{
				suitableTile.Dequeue();
				tileHeight.Dequeue();
			}
			suitableTile.Enqueue(SuitableGroundTile(x, y));
			bool isSuitableAltarTile = SuitableGroundTile(x, y, tileAboveCheck: true);
			suitableAltarTile.Enqueue(isSuitableAltarTile);
			if (isSuitableAltarTile)
			{
				altarBufferClose++;
			}
			tileHeight.Enqueue(y);
		}
		if (enoughSuitableTiles)
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// Returns true if the tile at the given coordinates is valid for the surface of the biome.
	/// </summary>
	public static bool SuitableGroundTile(int x, int y, bool tileAboveCheck = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[x, y];
		int type = ((Tile)(ref tile)).TileType;
		bool isSuitable = Sets.Stone[type] || type == 0 || Sets.Grass[type];
		isSuitable |= WorldGen.notTheBees && (type == 59 || type == 60);
		if (isSuitable && tileAboveCheck && WorldGen.InWorld(x, y - 1, 0))
		{
			tile = ((Tilemap)(ref Main.tile))[x, y - 1];
			type = ((Tile)(ref tile)).TileType;
			isSuitable = isSuitable && type != 488;
		}
		return isSuitable;
	}

	/// <summary>
	/// Return true if non-dirt/astroturf tile or one with non-default sloping/halfbrick
	/// </summary>
	private static bool IsLocationSuitableForExtendedReplacement(int x, int y, int astroturf)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		if (WorldGen.InWorld(x, y, 0))
		{
			Tile tile = ((Tilemap)(ref Main.tile))[x, y];
			if (((Tile)(ref tile)).HasTile && (SuitableGroundTile(x, y) || ((Tile)(ref tile)).TileType == astroturf) && !((Tile)(ref tile)).IsHalfBlock)
			{
				return (int)((Tile)(ref tile)).Slope > 0;
			}
			return true;
		}
		return false;
	}

	/// <summary>
	/// Returns true if the surface tile at <paramref name="middleX" /> is suitable for the platform. Same conditions as <see cref="M:ThoriumMod.WorldGeneration.Graveyard.GraveyardPass.SuitableGroundTile(System.Int32,System.Int32,System.Boolean)" />, but also checks tiles on the sides
	/// </summary>
	public static bool SuitablePlatformLocation(int middleX, in int[] surfaceY)
	{
		if (!SuitableGroundTile(middleX, surfaceY[middleX]))
		{
			return false;
		}
		int halfWidthCheck = 7;
		for (int x = middleX - halfWidthCheck; x < middleX + halfWidthCheck; x++)
		{
			if (!SuitableGroundTile(x, surfaceY[x]))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// Generates a dirt platform without any decoration
	/// </summary>
	public static PlatformData GenerateBasePlatform(UnifiedRandom rand, int middleX, int middleY, int width)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		int smoothedSidesForBottomRowsLeft = 0;
		int smoothedSidesForBottomRowsRight = 0;
		int topLeftX = middleX - width / 2;
		int height = 4;
		for (int j = 0; j < height; j++)
		{
			int y = middleY + j;
			if (j >= 2)
			{
				smoothedSidesForBottomRowsLeft += rand.Next(1, 3);
				smoothedSidesForBottomRowsRight += rand.Next(1, 3);
			}
			for (int i = 0; i < width; i++)
			{
				int x = topLeftX + i;
				if (i < smoothedSidesForBottomRowsLeft || i > width - 1 - smoothedSidesForBottomRowsRight)
				{
					continue;
				}
				WorldGen.PlaceTile(x, y, ModContent.TileType<GrimAstroturf>(), true, true, -1, 0);
				bool onLeftEdge = i == smoothedSidesForBottomRowsLeft;
				bool onRightEdge = i == width - 1 - smoothedSidesForBottomRowsRight;
				if (j < 1 || (!onLeftEdge && !onRightEdge))
				{
					continue;
				}
				Tile val;
				bool hasTile;
				if (!onLeftEdge)
				{
					if (!WorldGen.InWorld(x + 1, y, 0))
					{
						continue;
					}
					val = ((Tilemap)(ref Main.tile))[x + 1, y];
					hasTile = ((Tile)(ref val)).HasTile;
				}
				else
				{
					if (!WorldGen.InWorld(x - 1, y, 0))
					{
						continue;
					}
					val = ((Tilemap)(ref Main.tile))[x - 1, y];
					hasTile = ((Tile)(ref val)).HasTile;
				}
				if (!hasTile)
				{
					Tile tile = ((Tilemap)(ref Main.tile))[x, y];
					((Tile)(ref tile)).Slope = (SlopeType)(onLeftEdge ? 4 : 3);
				}
			}
		}
		return new PlatformData(new Point(topLeftX, middleY), width, height);
	}

	/// <summary>
	/// Generates a dirt platform with decoration, and walls below it, assuming default values for some parameters
	/// </summary>
	public static PlatformData GenerateFullPlatform(UnifiedRandom rand, int middleX, in int[] surfaceY, int middleY = -1, int width = -1, float xDir = float.MaxValue)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (middleY == -1)
		{
			middleY = surfaceY[middleX] - rand.Next(9, 13);
		}
		if (width == -1)
		{
			width = rand.Next(14, 18);
		}
		if (xDir == float.MaxValue)
		{
			xDir = 0.3f * Utils.NextFloat(rand, -1f, 1f);
		}
		PlatformData data = GenerateBasePlatform(rand, middleX, middleY, width);
		for (int i = 0; i < 3; i++)
		{
			int y = middleY + 3 + i;
			if (i == 2)
			{
				for (int j = 0; j < 2; j++)
				{
					Tile t = ((Tilemap)(ref Main.tile))[middleX, y + j];
					((Tile)(ref t)).ClearTile();
				}
				WorldGen.PlaceObject(middleX, y, 42, false, 3, 0, -1, -1);
			}
			else
			{
				Tile t2 = ((Tilemap)(ref Main.tile))[middleX, y];
				((Tile)(ref t2)).ClearTile();
				WorldGen.PlaceTile(middleX, y, ModContent.TileType<CutStoneBlockSlab>(), true, true, -1, 0);
			}
		}
		GenerateWallsUntilSurface(rand, middleX, middleY, width, in surfaceY, xDir);
		return data;
	}

	/// <summary>
	/// Creates a "column" of hourglass shaped walls from the top to whereever the surface is (in the direction of <paramref name="xDir" />). Wall types hardcoded.
	/// </summary>
	public static void GenerateWallsUntilSurface(UnifiedRandom rand, int middleX, int middleY, int width, in int[] surfaceY, float xDir = 0f)
	{
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		float floatMiddleX = (float)middleX + 0.5f;
		int currentMiddleY = middleY;
		int lowestY = 0;
		int topLeftX = middleX - width / 2;
		for (int i = 0; i < width; i++)
		{
			int x = topLeftX + i;
			int y = surfaceY[x];
			if (y != -1 && y > lowestY)
			{
				lowestY = y;
			}
		}
		int height = lowestY - currentMiddleY;
		List<Point> placedWallsToSmooth = new List<Point>();
		while (currentMiddleY <= lowestY)
		{
			currentMiddleY++;
			floatMiddleX += xDir;
			int currentMiddleX = (int)floatMiddleX;
			float yProgression = 1f - (float)(lowestY - currentMiddleY) / (float)height;
			float widthProgression = 2f * (float)Math.Pow(yProgression - 0.5f, 2.0) + 0.5f;
			int subsequentWallCounter = 0;
			bool subsequentWallAlternate = true;
			for (int side = -1; side <= 1; side += 2)
			{
				int sideWidth = (int)(Math.Min(Math.Ceiling(widthProgression * (float)width), width) / 2.0);
				for (int j = 0; j < sideWidth; j++)
				{
					int x2 = currentMiddleX + j * side;
					int y2 = currentMiddleY;
					bool? commonAlternateWall = null;
					int surfY = surfaceY[x2];
					if (surfY == -1 || y2 > surfY)
					{
						continue;
					}
					if (y2 >= surfY - 2 && (y2 != surfY - 2 || Utils.NextBool(rand, 4)))
					{
						subsequentWallCounter += rand.Next(subsequentWallAlternate ? 2 : 2);
						if (subsequentWallCounter > 4)
						{
							subsequentWallAlternate = !subsequentWallAlternate;
						}
						commonAlternateWall = subsequentWallAlternate;
					}
					int wallType = GetWallType(x2, y2, commonAlternateWall);
					SetWall(x2, y2, wallType);
					placedWallsToSmooth.Add(new Point(x2, y2));
				}
			}
		}
		int[] xx = new int[4] { 0, 1, 0, -1 };
		int[] yy = new int[4] { -1, 0, 1, 0 };
		List<Point> placedWallsToRemove = new List<Point>();
		foreach (Point point in placedWallsToSmooth)
		{
			int x3 = point.X;
			int y3 = point.Y;
			int invalidNeighborCount = 0;
			for (int k = 0; k < 4; k++)
			{
				int checkX = x3 + xx[k];
				int checkY = y3 + yy[k];
				if (!WorldGen.InWorld(checkX, checkY, 0))
				{
					continue;
				}
				Tile tile = ((Tilemap)(ref Main.tile))[checkX, checkY];
				if (!((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).WallType == 0)
				{
					invalidNeighborCount++;
					if (invalidNeighborCount > 2)
					{
						placedWallsToRemove.Add(point);
						break;
					}
				}
			}
		}
		foreach (Point point2 in placedWallsToRemove)
		{
			Tile tile2 = ((Tilemap)(ref Main.tile))[point2];
			((Tile)(ref tile2)).Clear((TileDataType)4);
			((Tile)(ref tile2)).Clear((TileDataType)8);
			if (!WorldGen.gen)
			{
				WorldGen.SquareWallFrame(point2.X, point2.Y, true);
			}
		}
		static int GetWallType(int num, int num2, bool? flag)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			if (!flag.HasValue)
			{
				return 16;
			}
			bool[] stone = Sets.Stone;
			Tile val = ((Tilemap)(ref Main.tile))[num, num2];
			if (!stone[((Tile)(ref val)).TileType])
			{
				if (WorldGen.InWorld(num, num2 + 1, 0))
				{
					bool[] stone2 = Sets.Stone;
					val = ((Tilemap)(ref Main.tile))[num, num2 + 1];
					if (stone2[((Tile)(ref val)).TileType])
					{
						goto IL_0054;
					}
				}
				if (!flag.Value)
				{
					return 271;
				}
				return 270;
			}
			goto IL_0054;
			IL_0054:
			return 274;
		}
	}

	public static void SetWall(int x, int y, int wallType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[x, y];
		((Tile)(ref tile)).Clear((TileDataType)4);
		((Tile)(ref tile)).Clear((TileDataType)8);
		((Tile)(ref tile)).WallType = (ushort)wallType;
		if (!WorldGen.gen)
		{
			WorldGen.SquareWallFrame(x, y, true);
		}
	}

	/// <summary>
	/// Generates an altar with its added foliage
	/// </summary>
	public static Rectangle GenerateAltar(int altarX, ref int[] surfaceY)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		int altarTileType = ModContent.TileType<CutStoneBlockSlab>();
		int floorRowY = surfaceY[altarX];
		int floorWidth = 7;
		int floorRowStartX = altarX - floorWidth / 2;
		for (int i = 0; i < floorWidth; i++)
		{
			int x = floorRowStartX + i;
			Tile t = ((Tilemap)(ref Main.tile))[x, floorRowY];
			((Tile)(ref t)).ClearEverything();
			WorldGen.PlaceTile(x, floorRowY, altarTileType, true, true, -1, 0);
		}
		int belowFloorRowY = floorRowY + 1;
		int belowFloorWidth = 5;
		int belowFloorRowStartX = altarX - belowFloorWidth / 2;
		for (int j = 0; j < belowFloorWidth; j++)
		{
			int x2 = belowFloorRowStartX + j;
			Tile t2 = ((Tilemap)(ref Main.tile))[x2, belowFloorRowY];
			((Tile)(ref t2)).ClearEverything();
			WorldGen.PlaceTile(x2, belowFloorRowY, altarTileType, true, true, -1, 0);
		}
		int aboveFloorRowY = floorRowY - 1;
		int aboveFloorWidth = 5;
		int aboveFloorRowStartX = altarX - aboveFloorWidth / 2;
		for (int k = 0; k < aboveFloorWidth; k++)
		{
			int x3 = aboveFloorRowStartX + k;
			Tile t3 = ((Tilemap)(ref Main.tile))[x3, aboveFloorRowY];
			((Tile)(ref t3)).ClearEverything();
			WorldGen.PlaceTile(x3, aboveFloorRowY, altarTileType, true, true, -1, 0);
			if (((Tile)(ref t3)).TileType == altarTileType)
			{
				if (k == 0)
				{
					((Tile)(ref t3)).Slope = (SlopeType)2;
				}
				if (k == aboveFloorWidth - 1)
				{
					((Tile)(ref t3)).Slope = (SlopeType)1;
				}
				if (surfaceY[x3] > aboveFloorRowY)
				{
					surfaceY[x3] = aboveFloorRowY;
				}
			}
		}
		int phylY = aboveFloorRowY - 1;
		WorldGen.PlaceObject(altarX, phylY, ModContent.TileType<AncientPhylactery>(), false, 0, 0, -1, -1);
		if (WorldGenerationSystem.NewBeginningsGraveRobberSpawnPos == WorldGenerationSystem.NewBeginningsGraveRobberSpawnPosDefault)
		{
			WorldGenerationSystem.NewBeginningsGraveRobberSpawnPos = new Vector2((float)(altarX * 16), (float)(phylY * 16));
		}
		int distanceForTorches = 3;
		int fenceType = 245;
		for (int l = 0; l <= 7; l++)
		{
			for (int dir = -1; dir <= 1; dir += 2)
			{
				int x4 = altarX + l * dir;
				int y = surfaceY[x4] - 1;
				if (y < 0 || l < distanceForTorches)
				{
					continue;
				}
				SetWall(x4, y, fenceType);
				if (l != distanceForTorches)
				{
					continue;
				}
				int postHeight = 3;
				for (int m = 1; m < postHeight; m++)
				{
					int postY = y - m;
					SetWall(x4, postY, fenceType);
					if (postY > -1 && m == postHeight - 1)
					{
						WorldGen.PlaceTile(x4, postY, 4, true, true, -1, 0);
						WorldGen.paintTile(x4, postY, (byte)27, false);
					}
				}
			}
		}
		int altarHalfSize = 7;
		int num = altarX - altarHalfSize;
		int yIncreaseUpwards = 5;
		int altarTopY = floorRowY - yIncreaseUpwards;
		return new Rectangle(num, altarTopY, 15, belowFloorRowY - altarTopY);
	}

	/// <summary>
	/// Calculates the area required for the altar to exist at the given <paramref name="altarX" />
	/// </summary>
	public static void GetAltarAreas(int altarX, in int[] surfaceY, out Rectangle areaToClear, out Rectangle areaToPlaceBase)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		int altarWidth = 15;
		int altarHalfSize = altarWidth / 2;
		int altarLeftX = altarX - altarHalfSize;
		int lowestAltarY = int.MaxValue;
		int highestAltarY = 0;
		for (int x = altarLeftX; x < altarLeftX + altarWidth; x++)
		{
			int y = surfaceY[x];
			if (y != -1 && y < lowestAltarY)
			{
				lowestAltarY = y;
			}
			if (y > highestAltarY)
			{
				highestAltarY = y;
			}
		}
		int yOffset = 5;
		int altarHeight = highestAltarY - lowestAltarY;
		areaToClear = new Rectangle(altarLeftX, lowestAltarY - yOffset, altarWidth, altarHeight + yOffset);
		int halfAltarHeight = altarHeight / 2;
		areaToPlaceBase = new Rectangle(altarLeftX, lowestAltarY + halfAltarHeight, altarWidth, altarHeight - halfAltarHeight);
	}

	/// <summary>
	/// Creates a flat surface to place the altar on
	/// </summary>
	public static void LevelAreaForAltar(Rectangle areaToClear, Rectangle areaToPlaceBase, ref int[] surfaceY)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		for (int x = ((Rectangle)(ref areaToClear)).Left; x < ((Rectangle)(ref areaToClear)).Right; x++)
		{
			for (int y = ((Rectangle)(ref areaToClear)).Top; y < ((Rectangle)(ref areaToClear)).Bottom; y++)
			{
				Tile t = ((Tilemap)(ref Main.tile))[x, y];
				((Tile)(ref t)).ClearEverything();
			}
		}
		for (int i = ((Rectangle)(ref areaToPlaceBase)).Left; i < ((Rectangle)(ref areaToPlaceBase)).Right; i++)
		{
			for (int j = ((Rectangle)(ref areaToPlaceBase)).Top; j < ((Rectangle)(ref areaToPlaceBase)).Bottom; j++)
			{
				WorldGen.PlaceTile(i, j, ModContent.TileType<GrimAstroturf>(), true, true, -1, 0);
			}
			surfaceY[i] = ((Rectangle)(ref areaToPlaceBase)).Top;
		}
	}

	/// <summary>
	/// Calls <see cref="M:ThoriumMod.WorldGeneration.Graveyard.GraveyardPass.LevelAreaForAltar(Microsoft.Xna.Framework.Rectangle,Microsoft.Xna.Framework.Rectangle,System.Int32[]@)" /> and <see cref="M:ThoriumMod.WorldGeneration.Graveyard.GraveyardPass.GenerateAltar(System.Int32,System.Int32[]@)" />, then adds it as a structure.
	/// </summary>
	public static void GenerateFullAltar(int altarX, ref int[] surfaceY)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GetAltarAreas(altarX, in surfaceY, out var areaToClear, out var areaToPlaceBase);
		LevelAreaForAltar(areaToClear, areaToPlaceBase, ref surfaceY);
		Rectangle altarBounds = GenerateAltar(altarX, ref surfaceY);
		if (WorldGen.gen)
		{
			GenVars.structures.AddProtectedStructure(altarBounds, 2);
		}
	}

	/// <summary>
	/// Generates a full graveyard, assuming the parameters are all valid
	/// </summary>
	public static Rectangle GenerateFullGraveyard(UnifiedRandom rand, List<PlatformData> platforms, ref int[] surfaceY, int startX, int endX, int altarX)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		GenerateFullAltar(altarX, ref surfaceY);
		ReplaceTerrainWithAstroturf(surfaceY, startX, endX);
		int range = endX - startX;
		GeneratePlatforms(rand, platforms, surfaceY, startX + 9, endX - 9, altarX);
		int[] subArray = surfaceY[startX..endX];
		int highestY = subArray.Min() - 2;
		int lowestY = subArray.Max() + 2;
		GenerateSolidSurfaceBuffer(highestY, lowestY, out var surfaceAfterPlatformsY, startX, endX);
		int treeCountTotal = platforms.Count + 1;
		GrowTrees(rand, surfaceAfterPlatformsY, startX, endX, treeCountTotal);
		PlaceMarkedGraveOnPlatforms(rand, platforms);
		int gravestonesToGenerate = 20 + range / 10;
		int goldenGravestonesToGenerate = rand.Next(2, 4);
		HashSet<int> goldenGravestoneIdx = PlaceGravestonesOnPlatforms(rand, platforms, goldenGravestonesToGenerate, GravestoneType.Gold);
		foreach (int item in goldenGravestoneIdx)
		{
			string text = ((object)Language.SelectRandom(Lang.CreateDialogFilter("Mods.ThoriumMod.GravestoneText"), rand)).ToString();
			Sign.TextSign(item, text);
		}
		gravestonesToGenerate -= goldenGravestoneIdx.Count;
		gravestonesToGenerate -= PlaceGravestonesOnPlatforms(rand, platforms, gravestonesToGenerate / 2).Count;
		Dictionary<int, int> highestPlatformSurfaceCoordinatesXToY = GetHighestPlatformSurfaceCoordinatesXToY(platforms);
		gravestonesToGenerate -= PlaceGravestonesBelowPlatforms(rand, startX, endX, in surfaceY, gravestonesToGenerate, highestPlatformSurfaceCoordinatesXToY).Count;
		if (gravestonesToGenerate > 0)
		{
			PlaceGravestonesOnPlatforms(rand, platforms, gravestonesToGenerate);
		}
		GenerateFencesOnPlatforms(highestPlatformSurfaceCoordinatesXToY);
		return GetGraveyardArea(platforms, in surfaceY, altarX);
	}

	public static void ReplaceTerrainWithAstroturf(int[] surfaceY, int startX, int endX)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		int astroturf = ModContent.TileType<GrimAstroturf>();
		for (int x = startX; x < endX; x++)
		{
			int maxYDepth = 3;
			for (int y = surfaceY[x]; y < surfaceY[x] + 20; y++)
			{
				if (!WorldGen.InWorld(x, y, 0))
				{
					continue;
				}
				Tile tile = ((Tilemap)(ref Main.tile))[x, y];
				if (SuitableGroundTile(x, y))
				{
					if (y >= surfaceY[x] + maxYDepth && !IsLocationSuitableForExtendedReplacement(x - 1, y - 1, astroturf) && !IsLocationSuitableForExtendedReplacement(x + 1, y - 1, astroturf))
					{
						break;
					}
					SlopeType slope = ((Tile)(ref tile)).Slope;
					bool halfBlock = ((Tile)(ref tile)).IsHalfBlock;
					((Tile)(ref tile)).ClearTile();
					WorldGen.PlaceTile(x, y, astroturf, true, true, -1, 0);
					((Tile)(ref tile)).Slope = slope;
					((Tile)(ref tile)).IsHalfBlock = halfBlock;
				}
			}
		}
	}

	/// <summary>
	/// Generates pre-placed and random platforms in the area. Assumes the altar was already placed
	/// </summary>
	public static void GeneratePlatforms(UnifiedRandom rand, List<PlatformData> platforms, int[] surfaceY, int startX, int endX, int altarX)
	{
		bool tallPlatformPlaced = false;
		int smallPlatformHeight = rand.Next(9, 13);
		int largePlatformHeight = smallPlatformHeight + 13 - 1;
		PlatformData tallPlatform = default(PlatformData);
		int tallPlatformAttempts = 0;
		int tallPlatformAttemptsMax = 10000;
		while (!tallPlatformPlaced && tallPlatformAttempts < tallPlatformAttemptsMax)
		{
			tallPlatformAttempts++;
			int x = rand.Next(startX, endX);
			int distFromAltar = Math.Abs(x - altarX);
			if (distFromAltar >= 12 && distFromAltar < 20)
			{
				int y = surfaceY[x];
				if (y != -1 && y <= surfaceY[altarX] + 10 && SuitablePlatformLocation(x, in surfaceY))
				{
					tallPlatform = GenerateFullPlatform(rand, x, in surfaceY, y - largePlatformHeight, -1, (float)Math.Sign(x - altarX) * 0.23f);
					tallPlatformPlaced = true;
				}
			}
		}
		if (tallPlatformPlaced)
		{
			platforms.Add(tallPlatform);
			int smallPlatformX = tallPlatform.X + tallPlatform.Width / 2;
			smallPlatformX += Math.Sign(smallPlatformX - altarX) * tallPlatform.Width / 2;
			platforms.Add(GenerateFullPlatform(rand, smallPlatformX, in surfaceY, surfaceY[smallPlatformX] - smallPlatformHeight, -1, 0f));
			bool oppositePlatformPlaced = false;
			int oppositePlatformAttempts = 0;
			int oppositePlatformAttemptsMax = 1000;
			int oppositePlatformSide = -Math.Sign(smallPlatformX - altarX);
			int oppositePlatformWidth = rand.Next(14, 18);
			int oppositePlatformCombinedOffset = oppositePlatformWidth / 2 + 7;
			int oppositePlatformMaxRange = 30;
			while (!oppositePlatformPlaced && oppositePlatformAttempts < oppositePlatformAttemptsMax)
			{
				int x2;
				if (oppositePlatformSide == 1)
				{
					int leftX = Math.Min(altarX + oppositePlatformCombinedOffset, endX);
					int rightX = Math.Min(leftX + oppositePlatformMaxRange, endX) + 1;
					x2 = rand.Next(leftX, rightX);
				}
				else
				{
					int rightX2 = Math.Max(altarX - oppositePlatformCombinedOffset, startX);
					int leftX2 = Math.Max(rightX2 - oppositePlatformMaxRange, startX) - 1;
					x2 = rand.Next(leftX2, rightX2);
				}
				oppositePlatformAttempts++;
				if (surfaceY[x2] != -1 && SuitablePlatformLocation(x2, in surfaceY))
				{
					platforms.Add(GenerateFullPlatform(rand, x2, in surfaceY, -1, oppositePlatformWidth, Utils.NextFloat(rand, 0.2f) - 0.1f));
					oppositePlatformPlaced = true;
				}
			}
		}
		int range = endX - startX;
		int platformTotal = Utils.ToInt(!tallPlatformPlaced) * 3 + range / 50;
		int platformCount = 0;
		int platformAttempts = 0;
		int platformAttemptsMax = 10000;
		while (platformCount < platformTotal && platformAttempts < platformAttemptsMax)
		{
			int platformWidth = rand.Next(14, 18);
			int platformHeight = rand.Next(9, 13);
			int x3 = rand.Next(startX, endX);
			platformAttempts++;
			if (Math.Abs(x3 - altarX) < 15)
			{
				continue;
			}
			int y2 = surfaceY[x3];
			if (y2 == -1)
			{
				continue;
			}
			y2 -= platformHeight;
			if (!SuitablePlatformLocation(x3, in surfaceY))
			{
				continue;
			}
			bool canPlace = true;
			int halfWidth = platformWidth / 2;
			foreach (PlatformData platform in platforms)
			{
				int platformX = platform.X;
				if (platformX - halfWidth <= x3 && x3 <= platformX + platform.Width + halfWidth)
				{
					canPlace = false;
				}
			}
			if (canPlace)
			{
				platforms.Add(GenerateFullPlatform(rand, x3, in surfaceY, y2, platformWidth));
				platformCount++;
			}
		}
	}

	/// <summary>
	/// Grows trees up to <paramref name="totalCount" />
	/// </summary>
	public static void GrowTrees(UnifiedRandom rand, int[] surfaceY, int startX, int endX, int totalCount)
	{
		int count = 0;
		int attemptsTotal = 100;
		int attempts = 0;
		HashSet<int> placedTreeX = new HashSet<int>();
		while (count < totalCount && attempts < attemptsTotal)
		{
			attempts++;
			int x = rand.Next(startX, endX);
			int y = surfaceY[x];
			if (WorldGen.InWorld(x, y, 0) && !placedTreeX.Contains(x) && WorldGen.GrowTree(x, y))
			{
				count++;
				placedTreeX.Add(x);
			}
		}
	}

	/// <summary>
	/// Places a single Marked Grave on a random platform
	/// </summary>
	public static bool PlaceMarkedGraveOnPlatforms(UnifiedRandom rand, List<PlatformData> platforms)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int attempts = 0;
		int attemptsTotal = 1000;
		bool placed = false;
		IOrderedEnumerable<PlatformData> newList = platforms.OrderBy((PlatformData p) => rand.Next());
		while (!placed && attempts < attemptsTotal)
		{
			attempts++;
			foreach (PlatformData platform in newList)
			{
				int x = platform.X + rand.Next(platform.Width);
				int y = platform.Y - 1;
				placed = PlaceMarkedGrave(x, y);
				if (placed)
				{
					WorldGenerationSystem.NewBeginningsGraveRobberSpawnPos = new Vector2((float)(x * 16), (float)(y * 16));
					break;
				}
			}
		}
		return placed;
	}

	/// <summary>
	/// Places the Marked Grave
	/// </summary>
	public static bool PlaceMarkedGrave(int x, int y)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		TileObject objectData = default(TileObject);
		if (TileObject.CanPlace(x, y, ModContent.TileType<MarkedGraveTileTrue>(), 0, 1, ref objectData, false, (int?)null, false))
		{
			return TileObject.Place(objectData);
		}
		return false;
	}

	/// <summary>
	/// Places gravestones of the given <paramref name="gravestoneType" /> on platforms up to <paramref name="totalCount" />
	/// </summary>
	public static HashSet<int> PlaceGravestonesOnPlatforms(UnifiedRandom rand, List<PlatformData> platforms, int totalCount, GravestoneType gravestoneType = GravestoneType.Regular)
	{
		HashSet<int> placedGravestones = new HashSet<int>();
		int attempts = 0;
		int attemptsTotal = 1000;
		while (placedGravestones.Count < totalCount && attempts < attemptsTotal)
		{
			attempts++;
			foreach (PlatformData platform in platforms)
			{
				int x = platform.X + rand.Next(platform.Width);
				int y = platform.Y - 1;
				int index = PlaceGravestone(rand, x, y, gravestoneType);
				if (index >= 0)
				{
					placedGravestones.Add(index);
					break;
				}
			}
		}
		return placedGravestones;
	}

	/// <summary>
	/// Places a single gravestone of the given <paramref name="gravestoneType" />
	/// </summary>
	public static int PlaceGravestone(UnifiedRandom rand, int x, int y, GravestoneType gravestoneType = GravestoneType.Regular)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int index = -1;
		int style = ((gravestoneType == GravestoneType.Regular) ? rand.Next(6) : rand.Next(6, 11));
		bool placed = false;
		TileObject objectData = default(TileObject);
		if (TileObject.CanPlace(x, y, 85, style, Utils.ToDirectionInt(Utils.NextBool(rand)), ref objectData, false, (int?)null, false))
		{
			placed = TileObject.Place(objectData);
		}
		if (placed)
		{
			index = Sign.ReadSign(x, y, true);
		}
		return index;
	}

	/// <summary>
	/// Places gravestones of the given <paramref name="gravestoneType" /> on the surface below platforms up to <paramref name="totalCount" />
	/// </summary>
	public static HashSet<int> PlaceGravestonesBelowPlatforms(UnifiedRandom rand, int startX, int endX, in int[] surfaceY, int totalCount, Dictionary<int, int> highestPlatformSurfaceCoordinatesXToY = null, GravestoneType gravestoneType = GravestoneType.Regular)
	{
		HashSet<int> placedGravestones = new HashSet<int>();
		int attempts = 0;
		int attemptsTotal = 10000;
		while (placedGravestones.Count < totalCount && attempts < attemptsTotal)
		{
			int x = rand.Next(startX, endX);
			attempts++;
			if (highestPlatformSurfaceCoordinatesXToY == null || highestPlatformSurfaceCoordinatesXToY.ContainsKey(x))
			{
				int y = surfaceY[x] - 1;
				int index = PlaceGravestone(rand, x, y, gravestoneType);
				if (index >= 0)
				{
					placedGravestones.Add(index);
				}
			}
		}
		return placedGravestones;
	}

	/// <summary>
	/// Calculates the topmost surface y for all platforms, respecting overlap.
	/// <br>(Imagine rain causing wet surfaces, this is what the method returns)</br>
	/// </summary>
	public static Dictionary<int, int> GetHighestPlatformSurfaceCoordinatesXToY(List<PlatformData> platforms)
	{
		Dictionary<int, int> dict = new Dictionary<int, int>();
		foreach (PlatformData platform in platforms)
		{
			for (int i = 0; i < platform.Width; i++)
			{
				int x = platform.X + i;
				int y = platform.Y;
				if (!dict.TryGetValue(x, out var existingY) || y < existingY)
				{
					dict[x] = y;
				}
			}
		}
		return dict;
	}

	/// <summary>
	/// Generates fences along <paramref name="highestPlatformSurfaceCoordinatesXToY" />
	/// </summary>
	public static void GenerateFencesOnPlatforms(Dictionary<int, int> highestPlatformSurfaceCoordinatesXToY)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int fenceType = 245;
		foreach (KeyValuePair<int, int> pair in highestPlatformSurfaceCoordinatesXToY)
		{
			int x = pair.Key;
			int y = pair.Value;
			int wallY = y - 1;
			SetWallSafe(x, wallY, fenceType);
			Tile val = ((Tilemap)(ref Main.tile))[x - 1, y];
			if (((Tile)(ref val)).HasTile)
			{
				val = ((Tilemap)(ref Main.tile))[x + 1, y];
				if (((Tile)(ref val)).HasTile)
				{
					continue;
				}
			}
			SetWallSafe(x, wallY - 1, fenceType);
		}
		static void SetWallSafe(int num, int num2, int type)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			Tile val2 = ((Tilemap)(ref Main.tile))[num, num2];
			if (((Tile)(ref val2)).WallType == 0)
			{
				SetWall(num, num2, type);
			}
		}
	}

	/// <summary>
	/// Returns the bounds of the finished graveyard biome by including platforms and altar
	/// </summary>
	public static Rectangle GetGraveyardArea(List<PlatformData> platforms, in int[] surfaceY, int altarX)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		int leftX = Main.maxTilesX;
		int rightX = 0;
		int highestY = Main.maxTilesY;
		foreach (PlatformData platform in platforms)
		{
			int xl = platform.X;
			if (xl < leftX)
			{
				leftX = xl;
			}
			int xr = xl + platform.Width;
			if (xr > rightX)
			{
				rightX = xr;
			}
			int y = platform.Y;
			if (y < highestY)
			{
				highestY = y;
			}
		}
		if (altarX <= leftX)
		{
			leftX = altarX - 7;
		}
		if (altarX >= rightX)
		{
			rightX = altarX + 7;
		}
		int lowestY = 0;
		int width = rightX - leftX;
		for (int i = 0; i < width; i++)
		{
			int x = leftX + i;
			int y2 = surfaceY[x];
			if (y2 != -1 && y2 > lowestY)
			{
				lowestY = y2;
			}
		}
		return new Rectangle(leftX, highestY, width, lowestY - highestY);
	}
}
