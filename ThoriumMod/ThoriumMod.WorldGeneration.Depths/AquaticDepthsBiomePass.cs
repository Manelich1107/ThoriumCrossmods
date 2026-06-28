using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BossQueenJellyfish;
using ThoriumMod.Items.Depths;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;
using ThoriumMod.Walls;

namespace ThoriumMod.WorldGeneration.Depths;

public class AquaticDepthsBiomePass : GenPass
{
	private readonly Mod mod;

	private const float LAYER_WEIGHT = 600f;

	private const int BEACH_WIDTH = 380;

	private const int DIGPOINT_X_DISTANCE_FROM_WORLD_EDGE = 190;

	private const int BIOME_CENTER_DEPTH_UNDER_OCEAN = 90;

	private HashSet<Point> _tilesToMorph = new HashSet<Point>();

	private HashSet<Point> _tilesToAvoid = new HashSet<Point>();

	private HashSet<Point> _tilesOceanScanned = new HashSet<Point>();

	private HashSet<Point> _currentRoomTiles = new HashSet<Point>();

	private HashSet<Point> _roomStartPoints = new HashSet<Point>();

	private bool[] _biomeCanExpandOver = Array.Empty<bool>();

	private bool[] _biomeBasicStones = Array.Empty<bool>();

	private bool[] _biomeStonesThatCanTurnIntoOre = Array.Empty<bool>();

	private HashSet<ushort> _invalid_walls = new HashSet<ushort>();

	private int[] _oceanFloor = Array.Empty<int>();

	private Point _lowestMorphPoint;

	private Point _highestMorphPoint;

	private GenerationProgress _progress;

	private int lifeCrystals;

	private bool remnantsEnabled;

	private ushort _wallID_BehindStone = 154;

	private ushort _wallID_Room = 163;

	private ushort _tileID_BasicStone1 = 266;

	private ushort _tileID_BasicStone2 = 265;

	private ushort _tileID_RoomBorder = 263;

	private ushort _tileID_Ore = 264;

	private ushort _tileID_Ore2 = 267;

	private ushort _tileID_Ore3 = 268;

	private ushort _tileID_Ore4 = 47;

	private ushort _tileID_Gem0 = 66;

	private ushort _tileID_Gem1 = 67;

	private ushort _tileID_Gem2 = 45;

	private ushort _tileID_Gem3 = 46;

	private ushort _tileID_Gem4 = 63;

	private ushort _tileID_Gem5 = 65;

	private ushort _tileID_Gem6 = 64;

	private ushort _tileID_Gem7 = 68;

	private ushort _tileID_Gem8 = 7;

	private ushort _tileID_ChestPlatform = 262;

	private ushort _tileID_Chest = 21;

	public AquaticDepthsBiomePass(Mod ourmod)
		: base(ourmod.DisplayName + ": Aquatic Depths", 600.0)
	{
		mod = ourmod;
	}

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		_progress = progress;
		progress.Message = $"{mod.DisplayName}: {((ModBiome)ModContent.GetInstance<DepthsBiome>()).DisplayName}";
		AnnounceProgress("Starting!", 0f);
		Setup();
		int beachDir = -1;
		if (GenVars.dungeonX < Main.maxTilesX / 2)
		{
			beachDir = 1;
		}
		AnnounceProgress("Finding Good spot's X", 0.01f);
		int biomeCenterX = GetBiomeCenterX(beachDir);
		AnnounceProgress("Finding Good spot's Y", 0.02f);
		int beachSpotY = Scan_FindSandHeight(biomeCenterX, (int)Main.worldSurface / 2, (int)Main.worldSurface + 100);
		int num = beachSpotY;
		beachSpotY = Scan_FindOceanCaveFloor(biomeCenterX, beachSpotY, (int)Main.worldSurface + 150, out var _);
		AnnounceProgress("Scanning the beach!", 0.03f);
		Scan_AvoidBeach(biomeCenterX, beachSpotY);
		int biomeCenterY = beachSpotY + 90;
		bool florida = false;
		if (num == beachSpotY && IsFloridaStyleOcean(biomeCenterX, beachSpotY, beachDir))
		{
			florida = true;
			biomeCenterY += 85;
		}
		AnnounceProgress("Scanning for morphable tiles!", 0.1f);
		int elipticScanDistanceFromWorldEdge = 80;
		Scan_SelectEliptic(new Vector2((float)((beachDir == 1) ? (Main.maxTilesX - elipticScanDistanceFromWorldEdge) : elipticScanDistanceFromWorldEdge), (float)biomeCenterY), Utils.SafeNormalize(new Vector2((float)(-beachDir), 0.4f), Vector2.Zero));
		AnnounceProgress("Digging a tunnel into the beach!", 0.2f);
		int offsetTowardsEdge = 30;
		int drillingX = GetBiomeCenterX(beachDir, offsetTowardsEdge);
		beachSpotY = Scan_FindSandHeight(drillingX, (int)Main.worldSurface / 2, (int)Main.worldSurface + 100);
		int num2 = beachSpotY;
		beachSpotY = Scan_FindOceanCaveFloor(drillingX, beachSpotY, (int)Main.worldSurface + 200, out var floorDepth2);
		int digTunnelHeight = 70;
		if (num2 != beachSpotY && floorDepth2 > 0)
		{
			digTunnelHeight = floorDepth2;
		}
		if (florida)
		{
			digTunnelHeight += 85;
		}
		beachSpotY -= 3;
		digTunnelHeight += 6;
		int tunnelWidth = WorldGen.genRand.Next(8, 12);
		Point tunnelBottomSpot = default(Point);
		((Point)(ref tunnelBottomSpot))._002Ector(drillingX, beachSpotY + digTunnelHeight);
		Point tunnelTopSpot = default(Point);
		((Point)(ref tunnelTopSpot))._002Ector(GetBiomeCenterX(beachDir, offsetTowardsEdge + tunnelWidth / 2), beachSpotY);
		MorphStep_0_DigTunnel(tunnelTopSpot, tunnelBottomSpot, tunnelWidth);
		AnnounceProgress("Calculating some data!", 0.22f);
		MorphStep_1_CalculateData();
		AnnounceProgress("First stone pass...", 0.3f);
		MorphStep_2_FirstStoneFill();
		AnnounceProgress("Second stone pass...", 0.35f);
		MorphStep_3_SecondStoneFill();
		MorphStep_4_CutHolesForRooms(tunnelBottomSpot + new Point(0, -8));
		MorphStep_4_1_CutHolesForRooms(0.4f, 0.9f);
		AnnounceProgress("Adding ore chunks!", 0.9f);
		MorphStep_5_AddOreChunks();
		AnnounceProgress("Adding more ore chunks!", 0.91f);
		MorphStep_5_1_AddOreChunks();
		AnnounceProgress("Adding even more ore chunks!", 0.92f);
		MorphStep_5_2_AddOreChunks();
		AnnounceProgress("Adding gems!", 0.93f);
		MorphStep_5_3_AddOreChunks();
		MorphStep_5_4_AddOreChunks();
		MorphStep_5_5_AddOreChunks();
		MorphStep_5_6_AddOreChunks();
		MorphStep_5_7_AddOreChunks();
		MorphStep_5_8_AddOreChunks();
		MorphStep_5_9_AddOreChunks();
		MorphStep_5_10_AddOreChunks();
		MorphStep_5_11_AddOreChunks();
		MorphStep_5_12_AddOreChunks();
		MorphStep_5_13_AddLifeCrystals();
		AnnounceProgress("Adding chest platforms!", 0.95f);
		MorphStep_6_AddChestPlatforms();
		AnnounceProgress("Adding water and smoothing!", 0.96f);
		MorphStep_7_LastTouches();
		PostStep_1_CalculateBounds();
	}

	private void Setup()
	{
		remnantsEnabled = ModLoader.HasMod("Remnants");
		SetupTileIDs();
		SetupCollections();
	}

	private void SetupTileIDs()
	{
		_wallID_BehindStone = (ushort)ModContent.WallType<MarineWall>();
		_wallID_Room = (ushort)ModContent.WallType<MarineWall>();
		_tileID_BasicStone1 = (ushort)ModContent.TileType<LeakyMarineBlock>();
		_tileID_BasicStone2 = (ushort)ModContent.TileType<LeakyMossyMarineBlock>();
		_tileID_RoomBorder = (ushort)ModContent.TileType<LeakyMarineBlock>();
		_tileID_Ore = (ushort)ModContent.TileType<global::ThoriumMod.Tiles.Aquaite>();
		_tileID_Ore3 = (ushort)ModContent.TileType<Brack>();
		_tileID_Ore2 = GetGoldTierOre(random: false);
		_tileID_Ore4 = (ushort)ModContent.TileType<Brack>();
		_tileID_Gem0 = (ushort)ModContent.TileType<DepthsTopaz>();
		_tileID_Gem1 = (ushort)ModContent.TileType<DepthsAmethyst>();
		_tileID_Gem2 = (ushort)ModContent.TileType<DepthsOpal>();
		_tileID_Gem3 = (ushort)ModContent.TileType<DepthsAquamarine>();
		_tileID_Gem4 = (ushort)ModContent.TileType<DepthsSapphire>();
		_tileID_Gem5 = (ushort)ModContent.TileType<DepthsEmerald>();
		_tileID_Gem6 = (ushort)ModContent.TileType<DepthsRuby>();
		_tileID_Gem7 = (ushort)ModContent.TileType<DepthsDiamond>();
		_tileID_Gem8 = (ushort)ModContent.TileType<DepthsAmber>();
		_tileID_ChestPlatform = (ushort)ModContent.TileType<GlowingMarineBlock>();
		_tileID_Chest = (ushort)ModContent.TileType<DepthChestTile>();
	}

	/// <summary>
	/// Gets the tile type for the ore that is determined by the gold/plat decision from vanilla, or random
	/// <br />No need to check for dontStarveWorldGen here, <see cref="F:Terraria.WorldGen.SavedOreTiers.Gold" /> is never assigned to plat if that is true
	/// </summary>
	/// <param name="random">If it should be decided randomly instead of by <see cref="F:Terraria.WorldGen.SavedOreTiers.Gold" /></param>
	private ushort GetGoldTierOre(bool random)
	{
		return (ushort)(((random && Utils.NextBool(WorldGen.genRand)) || (!random && SavedOreTiers.Gold == 8)) ? ModContent.TileType<SynthGold>() : ModContent.TileType<SynthPlatinum>());
	}

	private void SetupCollections()
	{
		_tilesToMorph.Clear();
		_tilesToAvoid.Clear();
		int tilesCount = Conversion.Sand.Length;
		_biomeCanExpandOver = new bool[tilesCount];
		for (int i = 0; i < _biomeCanExpandOver.Length; i++)
		{
			if (Conversion.Sand[i] || Conversion.HardenedSand[i] || Conversion.Sandstone[i])
			{
				_biomeCanExpandOver[i] = true;
			}
		}
		_biomeCanExpandOver[324] = true;
		_biomeCanExpandOver[81] = true;
		_biomeCanExpandOver[495] = true;
		if (WorldGen.notTheBees)
		{
			_biomeCanExpandOver[229] = true;
		}
		if (remnantsEnabled)
		{
			_biomeCanExpandOver[315] = true;
			_biomeCanExpandOver[40] = true;
		}
		_biomeBasicStones = new bool[tilesCount];
		_biomeBasicStones[_tileID_BasicStone1] = true;
		_biomeBasicStones[_tileID_BasicStone2] = true;
		_biomeStonesThatCanTurnIntoOre = new bool[tilesCount];
		_biomeStonesThatCanTurnIntoOre[_tileID_BasicStone1] = true;
		_biomeStonesThatCanTurnIntoOre[_tileID_BasicStone2] = true;
		_biomeStonesThatCanTurnIntoOre[_tileID_RoomBorder] = true;
		_biomeStonesThatCanTurnIntoOre[0] = true;
		_biomeStonesThatCanTurnIntoOre[1] = true;
		_biomeStonesThatCanTurnIntoOre[59] = true;
		_biomeStonesThatCanTurnIntoOre[60] = true;
		_biomeStonesThatCanTurnIntoOre[70] = true;
		_biomeStonesThatCanTurnIntoOre[25] = true;
		_biomeStonesThatCanTurnIntoOre[203] = true;
		_biomeStonesThatCanTurnIntoOre[368] = true;
		_biomeStonesThatCanTurnIntoOre[367] = true;
		_biomeStonesThatCanTurnIntoOre[225] = true;
		_invalid_walls.UnionWith(new HashSet<ushort>
		{
			7, 94, 95, 8, 98, 99, 9, 96, 97, 3,
			83, 87
		});
		if (!WorldGen.notTheBees)
		{
			_invalid_walls.Add(86);
		}
		_oceanFloor = new int[Main.maxTilesX];
	}

	/// <summary>
	/// beach direction 1 is "right beach", everything else is "left beach", for simplification purposes
	/// </summary>
	/// <param name="beachDirection"></param>
	/// <returns></returns>
	private int GetBiomeCenterX(int beachDirection, int offsetTowardsEdge = 0)
	{
		if (beachDirection == 1)
		{
			return Main.maxTilesX - 190 + offsetTowardsEdge;
		}
		return 190 - offsetTowardsEdge;
	}

	/// <summary>
	/// Finds the height of sand at the given x point
	/// </summary>
	/// <param name="x"></param>
	/// <param name="minimumY"></param>
	/// <param name="maximumY"></param>
	/// <returns></returns>
	private int Scan_FindSandHeight(int x, int minimumY, int maximumY)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		int y;
		for (y = minimumY; y < maximumY; y++)
		{
			Tile t = Framing.GetTileSafely(x, y);
			if (((Tile)(ref t)).HasTile && (Conversion.Sand[((Tile)(ref t)).TileType] || (WorldGen.notTheBees && ((Tile)(ref t)).TileType == 229) || (remnantsEnabled && (((Tile)(ref t)).TileType == 40 || ((Tile)(ref t)).TileType == 315))))
			{
				return y;
			}
		}
		return y;
	}

	/// <summary>
	/// Finds the height of ocean cave floor at the given x point, assuming the current starting point is the ocean floor
	/// </summary>
	/// <param name="x"></param>
	/// <param name="startY"></param>
	/// <param name="maximumY"></param>
	/// <param name="floorDepth"></param>
	/// <returns><paramref name="startY" /> if no ocean cave floor found, otherwise the y of the ocean cave floor</returns>
	public static int Scan_FindOceanCaveFloor(int x, int startY, int maximumY, out int floorDepth)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		int y = startY;
		int ceilingY = 0;
		int floorY = 0;
		floorDepth = 0;
		int emptySpaceHeight = 0;
		for (; y < maximumY; y++)
		{
			Tile t = Framing.GetTileSafely(x, y);
			if (ceilingY == 0 || emptySpaceHeight <= 5)
			{
				if (!((Tile)(ref t)).HasTile || !Main.tileSolid[((Tile)(ref t)).TileType])
				{
					if (ceilingY == 0)
					{
						Tile above = Framing.GetTileSafely(x, y - 1);
						if (((Tile)(ref above)).HasTile && Main.tileSolid[((Tile)(ref above)).TileType])
						{
							ceilingY = y - 1;
						}
					}
					else
					{
						emptySpaceHeight++;
					}
				}
				else if (ceilingY > 0 && emptySpaceHeight <= 5)
				{
					ceilingY = 0;
					emptySpaceHeight = 0;
				}
			}
			else if (((Tile)(ref t)).HasTile && (Conversion.Sand[((Tile)(ref t)).TileType] || Conversion.HardenedSand[((Tile)(ref t)).TileType] || (WorldGen.notTheBees && ((Tile)(ref t)).TileType == 229)))
			{
				if (floorY == 0)
				{
					Tile val = ((Tilemap)(ref Main.tile))[x, y - 1];
					if (((Tile)(ref val)).LiquidAmount > 0)
					{
						floorY = y;
						floorDepth = 1;
						continue;
					}
				}
				floorDepth++;
			}
			else if (floorY > 0 && floorDepth <= 15)
			{
				floorY = 0;
				floorDepth = 0;
			}
			else if (floorY == 0)
			{
				emptySpaceHeight++;
			}
		}
		if (floorY > 0 && floorDepth > 15)
		{
			return floorY;
		}
		return startY;
	}

	public static bool IsFloridaStyleOcean(int x, int y, int dir)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		int inwardLength = 0;
		int outwardLength = 0;
		while (inwardLength < 40)
		{
			inwardLength++;
			int inwardX = x - dir * inwardLength;
			int inwardY = y - 10;
			Tile tile = ((Tilemap)(ref Main.tile))[inwardX, inwardY];
			if (((Tile)(ref tile)).HasTile && Main.tileSolid[((Tile)(ref tile)).TileType])
			{
				break;
			}
		}
		if (inwardLength >= 40)
		{
			return true;
		}
		while (outwardLength < 50)
		{
			outwardLength++;
			int outwardX = x + dir * outwardLength;
			int outwardY = y;
			if (!WorldGen.InWorld(outwardX, outwardY, 20))
			{
				return false;
			}
			for (; outwardY < Main.maxTilesX; outwardY++)
			{
				Tile tile2 = ((Tilemap)(ref Main.tile))[outwardX, outwardY];
				if (((Tile)(ref tile2)).HasTile && Main.tileSolid[((Tile)(ref tile2)).TileType])
				{
					break;
				}
			}
			if (outwardY - y >= 10)
			{
				if (outwardLength >= 10)
				{
					break;
				}
				return true;
			}
		}
		if (outwardLength >= 50)
		{
			return false;
		}
		return inwardLength > outwardLength;
	}

	/// <summary>
	/// scans tile that belong to the beach and puts them into a blacklist
	/// </summary>
	/// <param name="startX"></param>
	/// <param name="startY"></param>
	private void Scan_AvoidBeach(int startX, int startY)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldGen.InWorld(startX, startY, 0))
		{
			return;
		}
		List<Point> ptsCurrent = new List<Point>();
		List<Point> ptsNextIteration = new List<Point>();
		List<Point> ptsIterated = new List<Point>();
		ptsNextIteration.Add(new Point(startX, startY));
		Point p2 = default(Point);
		while (ptsNextIteration.Count > 0)
		{
			ptsCurrent.Clear();
			ptsCurrent.AddRange(ptsNextIteration);
			ptsNextIteration.Clear();
			while (ptsCurrent.Count > 0)
			{
				Point p = ptsCurrent[0];
				ptsIterated.Add(p);
				ptsCurrent.Remove(p);
				if (!WorldGen.InWorld(p.X, p.Y, 2) || _tilesOceanScanned.Contains(p))
				{
					continue;
				}
				Tile tile = ((Tilemap)(ref Main.tile))[p.X, p.Y];
				if (((Tile)(ref tile)).HasTile)
				{
					if (!_biomeCanExpandOver[((Tile)(ref tile)).TileType])
					{
						continue;
					}
				}
				else if (((Tile)(ref tile)).LiquidAmount < 1)
				{
					continue;
				}
				_tilesOceanScanned.Add(p);
				((Point)(ref p2))._002Ector(p.X - 1, p.Y);
				if (!ptsIterated.Contains(p2))
				{
					ptsNextIteration.Add(p2);
				}
				((Point)(ref p2))._002Ector(p.X + 1, p.Y);
				if (!ptsIterated.Contains(p2))
				{
					ptsNextIteration.Add(p2);
				}
				((Point)(ref p2))._002Ector(p.X, p.Y + 1);
				if (!ptsIterated.Contains(p2))
				{
					ptsNextIteration.Add(p2);
				}
			}
		}
	}

	/// <summary>
	/// scans tiles eliptically, prefering the direction of the dotProduct.
	/// </summary>
	/// <param name="from"></param>
	/// <param name="dotProductCog"></param>
	private void Scan_SelectEliptic(Vector2 from, Vector2 dotProductCog, float dotProductPower = 0.65f, float ditheringPower = 0.1f, float ditheringStart = 0.9f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		int XValue = (int)from.X;
		int Yvalue = (int)from.Y;
		int checkRadius = (int)(130f * (1f + dotProductPower * 3f));
		Vector2 dummy = Vector2.Zero;
		for (int x = XValue - checkRadius; x <= XValue + checkRadius; x++)
		{
			for (int y = Yvalue - checkRadius; y <= Yvalue + checkRadius; y++)
			{
				if (!WorldGen.InWorld(x, y, 10))
				{
					continue;
				}
				dummy.X = x;
				dummy.Y = y;
				float dist = Vector2.Distance(from, dummy);
				float dot = Vector2.Dot(dotProductCog, Utils.SafeNormalize(dummy - from, Vector2.UnitY));
				if (dot < 0f)
				{
					dot *= 1.5f;
				}
				dist *= 1f - dot * dotProductPower;
				if (dist > 130f * (ditheringStart + Utils.NextFloat(WorldGen.genRand) * ditheringPower))
				{
					continue;
				}
				if (dist > 130f * ditheringStart)
				{
					Tile val = ((Tilemap)(ref Main.tile))[x, y];
					if (!((Tile)(ref val)).HasTile)
					{
						continue;
					}
					bool[] tileSolid = Main.tileSolid;
					val = ((Tilemap)(ref Main.tile))[x, y];
					if (!tileSolid[((Tile)(ref val)).TileType])
					{
						continue;
					}
				}
				if (!CanMorphTile(x, y))
				{
					_tilesToAvoid.Add(new Point(x, y));
				}
				else
				{
					_tilesToMorph.Add(new Point(x, y));
				}
			}
		}
	}

	private void MorphStep_0_DigTunnel(Point top, Point bottom, int width)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		WorldGenerationSystem.CustomDigTunnel(top, bottom, width, width / 2, 1f, fillWithLiquid: true, WorldGen.genRand);
	}

	private void MorphStep_1_CalculateData()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		foreach (Point pt in _tilesOceanScanned)
		{
			_tilesToMorph.Remove(pt);
			if (pt.Y > _oceanFloor[pt.X])
			{
				_oceanFloor[pt.X] = pt.Y;
			}
		}
		int avoidance = 2;
		if (_tilesToAvoid.Count > 300)
		{
			avoidance = 1;
		}
		Point pt3 = default(Point);
		foreach (Point pt2 in _tilesToAvoid)
		{
			for (int x = pt2.X - avoidance; x <= pt2.X + avoidance; x++)
			{
				for (int y = pt2.Y - avoidance; y <= pt2.Y + avoidance; y++)
				{
					((Point)(ref pt3))._002Ector(x, y);
					if (_tilesToMorph.Contains(pt3))
					{
						_tilesToMorph.Remove(pt3);
					}
				}
			}
		}
		_highestMorphPoint = (_lowestMorphPoint = _tilesToMorph.First());
		foreach (Point pt4 in _tilesToMorph)
		{
			if (pt4.X < _lowestMorphPoint.X)
			{
				_lowestMorphPoint.X = pt4.X;
			}
			if (pt4.Y < _lowestMorphPoint.Y)
			{
				_lowestMorphPoint.Y = pt4.Y;
			}
			if (pt4.X > _highestMorphPoint.X)
			{
				_highestMorphPoint.X = pt4.X;
			}
			if (pt4.Y > _highestMorphPoint.Y)
			{
				_highestMorphPoint.Y = pt4.Y;
			}
		}
	}

	private void MorphStep_2_FirstStoneFill()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		int goodSandHeightMaximum = (int)MathHelper.Lerp((float)_lowestMorphPoint.Y, (float)_highestMorphPoint.Y, 0.1f);
		int goodwallHeightMinimum = (int)MathHelper.Lerp((float)_lowestMorphPoint.Y, (float)_highestMorphPoint.Y, 0.15f);
		foreach (Point pt in _tilesToMorph)
		{
			if (_oceanFloor[pt.X] <= pt.Y)
			{
				Tile t = Framing.GetTileSafely(pt.X, pt.Y);
				bool goodSand = ((Tile)(ref t)).HasTile && (Conversion.Sand[((Tile)(ref t)).TileType] || (WorldGen.notTheBees && ((Tile)(ref t)).TileType == 229)) && pt.Y < goodSandHeightMaximum;
				if (pt.Y > goodwallHeightMinimum || !goodSand)
				{
					((Tile)(ref t)).WallType = _wallID_BehindStone;
				}
				if (!goodSand)
				{
					((Tile)(ref t)).HasTile = true;
					((Tile)(ref t)).LiquidType = 0;
					((Tile)(ref t)).LiquidAmount = byte.MaxValue;
					((Tile)(ref t)).TileType = _tileID_BasicStone1;
					((Tile)(ref t)).IsActuated = false;
					((Tile)(ref t)).Slope = (SlopeType)0;
					((Tile)(ref t)).IsHalfBlock = false;
				}
			}
		}
	}

	private void MorphStep_3_SecondStoneFill()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < 10000; i++)
		{
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (((Tile)(ref tileSafely)).TileType != _tileID_BasicStone1)
			{
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 3600f)
				{
					tooClose = true;
					break;
				}
			}
			if (!tooClose)
			{
				spotsParsed.Add(spot);
				WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, MathHelper.Lerp(30f, 55f, Utils.NextFloat(WorldGen.genRand)), 10f, WorldGen.genRand.Next(80, 130), Utils.ToRotationVector2(Utils.NextFloatDirection(WorldGen.genRand)) * 4f, MorphAction_Stone1To2_ApplyInABlotch, DitherType.Circle);
				if (spotsParsed.Count >= 18)
				{
					break;
				}
			}
		}
	}

	private void MorphStep_4_CutHolesForRooms(Point from)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GenerateBiomeCaveRoom(from);
	}

	private void MorphStep_4_1_CutHolesForRooms(float progressStart, float progressNext)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < 1000000; i++)
		{
			AnnounceProgress("Polishing barnacles!", MathHelper.Lerp(progressStart, progressNext, (float)i / 1000000f));
			Point pt = Utils.Next<Point>(WorldGen.genRand, morphables);
			Vector2 spot = Utils.ToVector2(pt);
			Tile t = Framing.GetTileSafely(pt);
			if (!_biomeBasicStones[((Tile)(ref t)).TileType])
			{
				continue;
			}
			bool invalidated = false;
			Tile tileSafely;
			for (int x = pt.X - 35; x <= pt.X + 35; x++)
			{
				if (x < 1 || x >= Main.maxTilesX - 1)
				{
					invalidated = true;
					break;
				}
				bool[] biomeBasicStones = _biomeBasicStones;
				tileSafely = Framing.GetTileSafely(x, pt.Y);
				if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
				{
					invalidated = true;
					break;
				}
			}
			for (int y = pt.Y - 35; y <= pt.Y + 35; y++)
			{
				if (y < 1 || y >= Main.maxTilesY - 1)
				{
					invalidated = true;
					break;
				}
				bool[] biomeBasicStones2 = _biomeBasicStones;
				tileSafely = Framing.GetTileSafely(pt.X, y);
				if (!biomeBasicStones2[((Tile)(ref tileSafely)).TileType])
				{
					invalidated = true;
					break;
				}
			}
			if (invalidated)
			{
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 1600f)
				{
					tooClose = true;
					break;
				}
			}
			if (!tooClose)
			{
				spotsParsed.Add(spot);
				GenerateBiomeCaveRoom(pt);
				if (spotsParsed.Count >= 40)
				{
					break;
				}
			}
		}
	}

	private void MorphStep_5_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(100, 125);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(4, 8), 0f, WorldGen.genRand.Next(4, 8), Vector2.Zero, MorphAction_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_1_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(50, 75);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			if (WorldGen.drunkWorldGen)
			{
				_tileID_Ore2 = GetGoldTierOre(random: true);
			}
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(4, 8), 0f, WorldGen.genRand.Next(4, 8), Vector2.Zero, MorphAction2_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_2_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(75, 100);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction3_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_3_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(25, 30);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction4_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_4_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(23, 28);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction5_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_5_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(21, 26);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction6_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_6_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(19, 24);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction7_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_7_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(17, 22);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction8_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_8_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(15, 20);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction9_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_9_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(13, 18);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction10_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_10_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(11, 16);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction11_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_11_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(9, 14);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(2, 6), 0f, WorldGen.genRand.Next(3, 7), Vector2.Zero, MorphAction12_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_12_AddOreChunks()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> spotsParsed = new List<Vector2>();
		int amountOfChunks = WorldGen.genRand.Next(50, 75);
		int actualAttempts = 0;
		Point[] morphables = _tilesToMorph.ToArray();
		for (int i = 0; i < amountOfChunks; i++)
		{
			if (++actualAttempts >= amountOfChunks * 100)
			{
				break;
			}
			Point pt = morphables[WorldGen.genRand.Next(morphables.Length)];
			Vector2 spot = Utils.ToVector2(pt);
			bool[] biomeBasicStones = _biomeBasicStones;
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (!biomeBasicStones[((Tile)(ref tileSafely)).TileType])
			{
				i--;
				continue;
			}
			bool tooClose = false;
			foreach (Vector2 spot2 in spotsParsed)
			{
				if (Vector2.DistanceSquared(spot, spot2) < 25f)
				{
					tooClose = true;
					break;
				}
			}
			if (tooClose)
			{
				i--;
				continue;
			}
			spotsParsed.Add(spot);
			WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, WorldGen.genRand.Next(5, 12), 0f, WorldGen.genRand.Next(10, 24), Vector2.Zero, MorphAction13_StoneToOre, DitherType.Diamond);
		}
	}

	private void MorphStep_5_13_AddLifeCrystals()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		int tries = 0;
		lifeCrystals /= 4;
		while (lifeCrystals > 0 && tries++ <= 300000)
		{
			int i = (Utils.NextBool(WorldGen.genRand) ? WorldGen.genRand.Next(40, 400) : WorldGen.genRand.Next(Main.maxTilesX - 400, Main.maxTilesX - 40));
			int j = WorldGen.genRand.Next((int)Main.worldSurface, Main.maxTilesY / 2);
			Tile tile2 = ((Tilemap)(ref Main.tile))[i, j];
			if (((Tile)(ref tile2)).HasTile && (((Tile)(ref tile2)).TileType == _tileID_BasicStone1 || ((Tile)(ref tile2)).TileType == _tileID_BasicStone2) && WorldGen.InWorld(i, j - 1, 0) && WorldGen.InWorld(i - 1, j - 1, 0) && WorldGen.InWorld(i - 1, j - 2, 0) && WorldGen.InWorld(i, j - 2, 0))
			{
				Tile tile3 = ((Tilemap)(ref Main.tile))[i, j - 1];
				Tile tile4 = ((Tilemap)(ref Main.tile))[i - 1, j - 1];
				Tile tile5 = ((Tilemap)(ref Main.tile))[i - 1, j - 2];
				Tile tile6 = ((Tilemap)(ref Main.tile))[i, j - 2];
				if (!((Tile)(ref tile3)).HasTile && !((Tile)(ref tile4)).HasTile && !((Tile)(ref tile5)).HasTile && !((Tile)(ref tile6)).HasTile)
				{
					WorldGen.PlaceObject(i, j - 1, ModContent.TileType<LifeCrystal>(), false, 0, 0, -1, -1);
					lifeCrystals--;
				}
			}
		}
	}

	private void MorphStep_6_AddChestPlatforms()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		List<Point> _validChestSpots = new List<Point>(_roomStartPoints);
		_validChestSpots.RemoveAll((Point p) => !WorldGen.InWorld(p.X, p.Y, 47));
		int amountOfChests = Utils.Clamp<int>(_validChestSpots.Count / 4, 6, 12);
		List<int> rareItems = new List<int>
		{
			ModContent.ItemType<BubbleConch>(),
			ModContent.ItemType<AnglerBowl>(),
			ModContent.ItemType<RainStone>(),
			ModContent.ItemType<SteelDrum>(),
			ModContent.ItemType<SeaTurtlesBulwark>()
		};
		List<int> rareItems2 = new List<int>(rareItems);
		while (amountOfChests > 0 && _validChestSpots.Count > 0)
		{
			Point pt = _validChestSpots[WorldGen.genRand.Next(_validChestSpots.Count)];
			_validChestSpots.Remove(pt);
			GenerateBiomeChestPlatform(pt, out var chest);
			if (chest != null)
			{
				if (rareItems2.Count == 0)
				{
					rareItems2 = new List<int>(rareItems);
				}
				int rare = WorldGen.genRand.Next(rareItems2.Count);
				chest.item[0].SetDefaults(rareItems2[rare]);
				chest.item[0].Prefix(-1);
				rareItems2.RemoveAt(rare);
				amountOfChests--;
			}
		}
	}

	private void MorphStep_7_LastTouches()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		foreach (Point pt in _roomStartPoints)
		{
			FloodPlus(pt.X, pt.Y + 2);
		}
		foreach (Point pt2 in _tilesToMorph)
		{
			Tile t = ((Tilemap)(ref Main.tile))[pt2.X, pt2.Y];
			if (((Tile)(ref t)).HasTile && !Main.tileFrameImportant[((Tile)(ref t)).TileType] && ((Tile)(ref t)).TileType != _tileID_Ore)
			{
				Tile.SmoothSlope(pt2.X, pt2.Y, false, false);
				MorphAction_FillInDerpedWalls(pt2.X, pt2.Y);
				MorphAction_RemoveExposedWall(pt2.X, pt2.Y);
			}
			FloodTile(t);
		}
	}

	private void PostStep_1_CalculateBounds()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		int leftmostmarinerockX = -1;
		int rightmostmarinerockX = -1;
		int topmostmarinerockY = -1;
		int bottommostmarinerockY = -1;
		for (int j = 0; j < Main.maxTilesY; j++)
		{
			for (int i = 0; i < Main.maxTilesX; i++)
			{
				Tile tile = ((Tilemap)(ref Main.tile))[i, j];
				if (((Tile)(ref tile)).HasTile && (((Tile)(ref tile)).TileType == _tileID_BasicStone1 || ((Tile)(ref tile)).TileType == _tileID_BasicStone2))
				{
					if (leftmostmarinerockX == -1 || i < leftmostmarinerockX)
					{
						leftmostmarinerockX = i;
					}
					if (rightmostmarinerockX == -1 || i > rightmostmarinerockX)
					{
						rightmostmarinerockX = i;
					}
					if (topmostmarinerockY == -1 || j < topmostmarinerockY)
					{
						topmostmarinerockY = j;
					}
					if (bottommostmarinerockY == -1 || j > bottommostmarinerockY)
					{
						bottommostmarinerockY = j;
					}
				}
			}
		}
		int width = rightmostmarinerockX - leftmostmarinerockX;
		int height = bottommostmarinerockY - topmostmarinerockY;
		if (width >= 0 && height >= 0 && width < Main.maxTilesX && height < Main.maxTilesY)
		{
			WorldGenerationSystem.AquaticDepthsBounds = new Rectangle(leftmostmarinerockX, topmostmarinerockY, width, height);
		}
	}

	private void GenerateBiomeChestPlatform(Point pt, out Chest chest)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		for (int x = pt.X - 2; x <= pt.X + 3; x++)
		{
			Tile t = ((Tilemap)(ref Main.tile))[x, pt.Y];
			((Tile)(ref t)).ClearTile();
			((Tile)(ref t)).ClearEverything();
			((Tile)(ref t)).WallType = _wallID_Room;
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_ChestPlatform;
			((Tile)(ref t)).IsHalfBlock = false;
			((Tile)(ref t)).Slope = (SlopeType)0;
		}
		for (int i = pt.X - 1; i <= pt.X + 2; i++)
		{
			Tile t2 = ((Tilemap)(ref Main.tile))[i, pt.Y + 1];
			((Tile)(ref t2)).ClearTile();
			((Tile)(ref t2)).ClearEverything();
			((Tile)(ref t2)).WallType = _wallID_Room;
			((Tile)(ref t2)).HasTile = true;
			((Tile)(ref t2)).TileType = _tileID_ChestPlatform;
			((Tile)(ref t2)).IsHalfBlock = false;
			((Tile)(ref t2)).Slope = (SlopeType)0;
		}
		Tile left = ((Tilemap)(ref Main.tile))[pt.X - 2, pt.Y];
		((Tile)(ref left)).Slope = (SlopeType)5;
		Tile middleDown = ((Tilemap)(ref Main.tile))[pt.X - 1, pt.Y + 1];
		((Tile)(ref middleDown)).Slope = (SlopeType)5;
		Tile right = ((Tilemap)(ref Main.tile))[pt.X + 3, pt.Y];
		((Tile)(ref right)).Slope = (SlopeType)4;
		Tile rightDown = ((Tilemap)(ref Main.tile))[pt.X + 2, pt.Y + 1];
		((Tile)(ref rightDown)).Slope = (SlopeType)4;
		chest = null;
		WorldGen.PlaceTile(pt.X, pt.Y - 1, (int)_tileID_Chest, true, false, -1, 0);
		int chestIndex = Chest.FindChest(pt.X, pt.Y - 2);
		if (chestIndex != -1)
		{
			chest = Main.chest[chestIndex];
			GenerateBiomeChestLoot(chest.item);
		}
	}

	private void GenerateBiomeCaveRoom(Point pt)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		_currentRoomTiles.Clear();
		WorldGenerationSystem.CustomTileRunner(GenBase._random, pt, MathHelper.Lerp(15f, 35f, Utils.NextFloat(WorldGen.genRand)), 4f, WorldGen.genRand.Next(20, 40), new Vector2((float)(WorldGen.genRand.Next(2) * 2 - 1), Utils.NextFloatDirection(WorldGen.genRand) * 0.3f) * 4f, MorphAction_AssignAsRoomTile_ApplyInABlotch, Utils.NextBool(WorldGen.genRand, 2) ? DitherType.Diamond : DitherType.HorizontalElipse);
		List<Point> bordersAddedByThisRoom = new List<Point>();
		foreach (Point point in _currentRoomTiles)
		{
			for (int x = point.X - 1; x <= point.X + 1; x++)
			{
				for (int y = point.Y - 1; y <= point.Y + 1; y++)
				{
					if (!WorldGen.InWorld(x, y, 1))
					{
						continue;
					}
					Tile t = Framing.GetTileSafely(x, y);
					if (((Tile)(ref t)).WallType == _wallID_Room || !((Tile)(ref t)).HasTile || !CanMorphTile(x, y))
					{
						continue;
					}
					if (((Tile)(ref t)).TileType == _tileID_RoomBorder)
					{
						if (!bordersAddedByThisRoom.Contains(new Point(x, y)))
						{
							((Tile)(ref t)).ClearEverything();
							((Tile)(ref t)).WallType = _wallID_Room;
						}
					}
					else
					{
						((Tile)(ref t)).ClearEverything();
						((Tile)(ref t)).HasTile = true;
						((Tile)(ref t)).TileType = _tileID_RoomBorder;
						bordersAddedByThisRoom.Add(new Point(x, y));
					}
				}
			}
		}
		bordersAddedByThisRoom.Clear();
		_roomStartPoints.Add(pt);
	}

	private void GenerateBiomeChestLoot(Item[] cInventory)
	{
		int cIndex = 1;
		if (Utils.NextBool(WorldGen.genRand, 6))
		{
			cInventory[cIndex++].SetDefaults(ModContent.ItemType<JellyfishResonator>());
		}
		if (Utils.NextBool(WorldGen.genRand))
		{
			cInventory[cIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, new int[2]
			{
				ModContent.ItemType<global::ThoriumMod.Items.Depths.MarineKelp>(),
				ModContent.ItemType<MarineKelpSeeds>()
			}), WorldGen.genRand.Next(1, 4));
		}
		if (Utils.NextBool(WorldGen.genRand))
		{
			cInventory[cIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, new int[2]
			{
				GenVars.silverBar,
				GenVars.ironBar
			}), WorldGen.genRand.Next(5, 14));
		}
		if (Utils.NextBool(WorldGen.genRand))
		{
			cInventory[cIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, new int[2] { 965, 282 }), WorldGen.genRand.Next(15, 35));
		}
		if (Utils.NextBool(WorldGen.genRand, 3))
		{
			cInventory[cIndex++].SetDefaults(3196, WorldGen.genRand.Next(3, 10));
		}
		if (!Utils.NextBool(WorldGen.genRand, 3))
		{
			int[] obj = new int[4] { 2327, 291, 302, 0 };
			obj[3] = ModContent.ItemType<AquaPotion>();
			int[] potions = obj;
			cInventory[cIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, potions), WorldGen.genRand.Next(1, 3));
		}
		if (Utils.NextBool(WorldGen.genRand))
		{
			int[] potions2 = new int[4] { 299, 298, 304, 296 };
			cInventory[cIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, potions2), WorldGen.genRand.Next(1, 3));
		}
		if (Utils.NextBool(WorldGen.genRand, 3))
		{
			int[] potions3 = new int[3] { 2346, 2354, 2356 };
			cInventory[cIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, potions3), WorldGen.genRand.Next(1, 3));
		}
		if (Utils.NextBool(WorldGen.genRand))
		{
			cInventory[cIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, new int[3]
			{
				ModContent.ItemType<SpringWater>(),
				188,
				189
			}), WorldGen.genRand.Next(2, 6));
		}
		if (Utils.NextBool(WorldGen.genRand))
		{
			cInventory[cIndex++].SetDefaults(2350, WorldGen.genRand.Next(1, 3));
		}
		if (Utils.NextBool(WorldGen.genRand))
		{
			cInventory[cIndex++].SetDefaults(72, WorldGen.genRand.Next(50, 90));
		}
	}

	/// <summary>
	/// returns whether this tile can be morphed by this generation step - basically returns false for tiles that are too important to mess with
	/// </summary>
	private bool CanMorphTile(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (((Tile)(ref t)).TileType == 12)
		{
			lifeCrystals++;
			return !_invalid_walls.Contains(((Tile)(ref t)).WallType);
		}
		float shimmerDistSQ = WorldGen.shimmerSafetyDistance - 30;
		shimmerDistSQ *= shimmerDistSQ;
		if (Vector2D.DistanceSquared(new Vector2D((double)x, (double)y), GenVars.shimmerPosition) < (double)shimmerDistSQ)
		{
			return false;
		}
		if (Sets.GeneralPlacementTiles[((Tile)(ref t)).TileType] | (WorldGen.notTheBees && ((Tile)(ref t)).TileType == 225) | (WorldGen.remixWorldGen && (((Tile)(ref t)).TileType == 25 || ((Tile)(ref t)).TileType == 203)) | (((Tile)(ref t)).TileType == 70))
		{
			return !_invalid_walls.Contains(((Tile)(ref t)).WallType);
		}
		return false;
	}

	/// <summary>
	/// Floods up to 100x100 (so 10000) tiles worth, with water, from the point given
	/// </summary>
	private void FloodPlus(int x, int y)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldGen.InWorld(x, y, 0))
		{
			return;
		}
		List<Point> ptsCurrent = new List<Point>();
		List<Point> ptsNextIteration = new List<Point>();
		HashSet<Point> ptsIterated = new HashSet<Point>();
		ptsNextIteration.Add(new Point(x, y));
		Point p2 = default(Point);
		while (ptsNextIteration.Count > 0)
		{
			ptsCurrent.Clear();
			ptsCurrent.AddRange(ptsNextIteration);
			ptsNextIteration.Clear();
			while (ptsCurrent.Count > 0)
			{
				Point p = ptsCurrent[0];
				if (!WorldGen.InWorld(p.X, p.Y, 1) || ptsIterated.Contains(p))
				{
					ptsCurrent.Remove(p);
					continue;
				}
				ptsIterated.Add(p);
				ptsCurrent.Remove(p);
				Tile tile = ((Tilemap)(ref Main.tile))[p.X, p.Y];
				if (!WorldGen.SolidTile(p.X, p.Y, false) && ((Tile)(ref tile)).LiquidAmount == 0)
				{
					((Point)(ref p2))._002Ector(p.X - 1, p.Y);
					if (!ptsIterated.Contains(p2))
					{
						ptsNextIteration.Add(p2);
					}
					((Point)(ref p2))._002Ector(p.X + 1, p.Y);
					if (!ptsIterated.Contains(p2))
					{
						ptsNextIteration.Add(p2);
					}
					((Point)(ref p2))._002Ector(p.X, p.Y - 1);
					if (!ptsIterated.Contains(p2))
					{
						ptsNextIteration.Add(p2);
					}
					((Point)(ref p2))._002Ector(p.X, p.Y + 1);
					if (!ptsIterated.Contains(p2))
					{
						ptsNextIteration.Add(p2);
					}
				}
			}
		}
		if (ptsIterated.Count >= 10000)
		{
			return;
		}
		foreach (Point pt in ptsIterated)
		{
			FloodTile(((Tilemap)(ref Main.tile))[pt.X, pt.Y]);
		}
	}

	private void FloodTile(Tile t)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Tile)(ref t)).HasTile || (int)((Tile)(ref t)).Slope != 0 || ((Tile)(ref t)).IsHalfBlock)
		{
			((Tile)(ref t)).LiquidType = 0;
			((Tile)(ref t)).LiquidAmount = byte.MaxValue;
		}
	}

	/// <summary>
	/// really just a method to report the progress of the generation
	/// </summary>
	private void AnnounceProgress(string step, float totalProgress)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ && Utils.PressingShift(Main.keyState))
		{
			_progress.Message = $"{mod.DisplayName}: {((ModBiome)ModContent.GetInstance<DepthsBiome>()).DisplayName} - " + step;
		}
		_progress.Set((double)totalProgress);
	}

	private void MorphAction_Stone1To2_ApplyInABlotch(int sx, int sy)
	{
		if (Utils.NextFloat(WorldGen.genRand) > 0.3f)
		{
			MorphAction_Stone1To2(sx, sy);
			return;
		}
		for (int x = sx - 2; x <= sx + 2; x++)
		{
			for (int y = sy - 2; y <= sy + 2; y++)
			{
				if (WorldGen.InWorld(x, y, 1))
				{
					MorphAction_Stone1To2(x, y);
				}
			}
		}
	}

	private void MorphAction_Stone1To2(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (((Tile)(ref t)).TileType == _tileID_BasicStone1)
		{
			((Tile)(ref t)).TileType = _tileID_BasicStone2;
		}
	}

	private void MorphAction_AssignAsRoomTile_ApplyInABlotch(int sx, int sy)
	{
		if (Utils.NextFloat(WorldGen.genRand) > 0.3f)
		{
			MorphAction_AssignAsRoomTile(sx, sy);
			return;
		}
		for (int x = sx - 3; x <= sx + 3; x++)
		{
			for (int y = sy - 3; y <= sy + 3; y++)
			{
				if (WorldGen.InWorld(x, y, 1))
				{
					MorphAction_AssignAsRoomTile(x, y);
				}
			}
		}
	}

	private void MorphAction_AssignAsRoomTile(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeBasicStones[((Tile)(ref t)).TileType])
		{
			_currentRoomTiles.Add(new Point(x, y));
			((Tile)(ref t)).ClearEverything();
			((Tile)(ref t)).WallType = _wallID_Room;
		}
	}

	private void MorphAction_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Ore;
		}
	}

	private void MorphAction2_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Ore2;
		}
	}

	private void MorphAction3_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Ore3;
		}
	}

	private void MorphAction4_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem0;
		}
	}

	private void MorphAction5_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem1;
		}
	}

	private void MorphAction6_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem2;
		}
	}

	private void MorphAction7_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem3;
		}
	}

	private void MorphAction8_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem4;
		}
	}

	private void MorphAction9_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem5;
		}
	}

	private void MorphAction10_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem6;
		}
	}

	private void MorphAction11_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem7;
		}
	}

	private void MorphAction12_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Gem8;
		}
	}

	private void MorphAction13_StoneToOre(int x, int y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile t = Framing.GetTileSafely(x, y);
		if (_biomeStonesThatCanTurnIntoOre[((Tile)(ref t)).TileType])
		{
			((Tile)(ref t)).HasTile = true;
			((Tile)(ref t)).TileType = _tileID_Ore4;
		}
	}

	private void MorphAction_RemoveExposedWall(int sx, int sy)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		for (int x = sx - 1; x <= sx + 1; x++)
		{
			for (int y = sy - 1; y <= sy + 1; y++)
			{
				if (!WorldGen.InWorld(x, y, 1))
				{
					continue;
				}
				Tile val = ((Tilemap)(ref Main.tile))[x, y];
				if (((Tile)(ref val)).HasTile)
				{
					continue;
				}
				val = ((Tilemap)(ref Main.tile))[x, y];
				if (((Tile)(ref val)).WallType != _wallID_BehindStone)
				{
					val = ((Tilemap)(ref Main.tile))[x, y];
					if (((Tile)(ref val)).WallType != _wallID_Room)
					{
						val = ((Tilemap)(ref Main.tile))[sx, sy];
						((Tile)(ref val)).WallType = 0;
						return;
					}
				}
			}
		}
	}

	private void MorphAction_FillInDerpedWalls(int sx, int sy)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[sx, sy];
		if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == _tileID_RoomBorder && ((int)((Tile)(ref tile)).Slope != 0 || ((Tile)(ref tile)).IsHalfBlock))
		{
			((Tile)(ref tile)).WallType = _wallID_Room;
		}
	}
}
