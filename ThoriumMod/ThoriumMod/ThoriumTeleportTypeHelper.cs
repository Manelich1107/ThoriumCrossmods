using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using ThoriumMod.Utilities;

namespace ThoriumMod;

public static class ThoriumTeleportTypeHelper
{
	/// <summary>
	/// Potentially long-distance teleports (i.e. Magic Mirror)
	/// </summary>
	public static bool IsDestinationTeleport(ThoriumTeleportType tpType)
	{
		if (tpType != ThoriumTeleportType.TheseusThread && tpType != ThoriumTeleportType.JungleTemple && tpType != ThoriumTeleportType.DeathGazersGlass && tpType != ThoriumTeleportType.GatewayGlass && tpType != ThoriumTeleportType.SorcerersMirror && tpType != ThoriumTeleportType.MagicMirror && tpType != ThoriumTeleportType.SoulAnchor && tpType != ThoriumTeleportType.Revivify && tpType != ThoriumTeleportType.RedeemersStaff)
		{
			return tpType == ThoriumTeleportType.WormholeMirror;
		}
		return true;
	}

	/// <summary>
	/// Not long-distance teleports (i.e. Rod of Discord)
	/// </summary>
	public static bool IsGameplayTeleport(ThoriumTeleportType tpType)
	{
		if (tpType != ThoriumTeleportType.SandShiftersPouch && tpType != ThoriumTeleportType.TechniqueShadowDance && tpType != ThoriumTeleportType.DarkGate)
		{
			return tpType == ThoriumTeleportType.GardenersSheath;
		}
		return true;
	}

	private static Vector2 RemnantsModJungleTempleTeleport(Player player, int minX, int maxX, int minY, int maxY)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		int doorX = 0;
		int doorY = 0;
		int outsideSide = 0;
		int wallT = 87;
		for (int x = minX; x < maxX; x++)
		{
			for (int y = minY; y < maxY; y++)
			{
				Tile tile = ((Tilemap)(ref Main.tile))[x, y];
				if (!((Tile)(ref tile)).HasTile || ((Tile)(ref tile)).TileType != 10 || ((Tile)(ref tile)).TileFrameY < 594 || ((Tile)(ref tile)).TileFrameY > 646)
				{
					continue;
				}
				Tile val = ((Tilemap)(ref Main.tile))[x - 1, y];
				if (((Tile)(ref val)).WallType == wallT)
				{
					val = ((Tilemap)(ref Main.tile))[x + 1, y];
					if (((Tile)(ref val)).WallType != wallT)
					{
						outsideSide = 1;
						doorX = x;
						doorY = y;
						break;
					}
				}
				val = ((Tilemap)(ref Main.tile))[x - 1, y];
				if (((Tile)(ref val)).WallType != wallT)
				{
					val = ((Tilemap)(ref Main.tile))[x + 1, y];
					if (((Tile)(ref val)).WallType == wallT)
					{
						outsideSide = -1;
						doorX = x;
						doorY = y;
						break;
					}
				}
			}
		}
		if (outsideSide == 0)
		{
			return ((Entity)player).Center;
		}
		int playerRange = 20;
		int playerMinX = ((outsideSide != 1) ? (doorX - playerRange) : doorX);
		int playerMinY = doorY - playerRange;
		RandomTeleportationAttemptSettings settings = new RandomTeleportationAttemptSettings
		{
			avoidLava = true,
			avoidHurtTiles = true,
			attemptsBeforeGivingUp = 1000,
			maximumFallDistanceFromOrignalPoint = 30
		};
		bool canSpawn = false;
		Vector2 vector = player.CheckForGoodTeleportationSpot(ref canSpawn, playerMinX, playerRange, playerMinY, playerRange, settings);
		if (canSpawn)
		{
			return vector;
		}
		return ((Entity)player).Center;
	}

	public static Vector2 GetJungleTempleTeleportLocation(Player player)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 1)
		{
			return ((Entity)player).Center;
		}
		int minX = 40;
		int maxX = Main.maxTilesX - 40;
		int minY = 40;
		int maxY = Main.maxTilesY - 40;
		Dictionary<Point, Vector2> pointsToEmptyNeighborDist = GetJungleTempleEdgePoints(minX, maxX, minY, maxY);
		if (pointsToEmptyNeighborDist.Count <= 0)
		{
			return ((Entity)player).Center;
		}
		if (pointsToEmptyNeighborDist.Count > 420)
		{
			return RemnantsModJungleTempleTeleport(player, minX, maxX, minY, maxY);
		}
		if (!TruncateToBiggestWallCluster(pointsToEmptyNeighborDist))
		{
			return ((Entity)player).Center;
		}
		List<Point> longestPath = GetLongestPathMk1(pointsToEmptyNeighborDist);
		Vector2 totalVector = Vector2.Zero;
		for (int i = 0; i < longestPath.Count; i++)
		{
			totalVector += pointsToEmptyNeighborDist[longestPath[i]] * 16f;
		}
		Vector2 pathBetweenFirstAndLastPoint = Utils.ToVector2(longestPath[longestPath.Count - 1]) - Utils.ToVector2(longestPath[0]);
		Point middlePoint = Utils.ToPoint(Utils.ToVector2(longestPath[0]) + pathBetweenFirstAndLastPoint / 2f);
		middlePoint = longestPath[longestPath.Count / 2];
		int playerRange = 20;
		int playerMinX = ((!(totalVector.X >= 0f)) ? (middlePoint.X - playerRange) : middlePoint.X);
		int playerMinY = ((!(totalVector.Y > 0f)) ? (middlePoint.Y - playerRange) : middlePoint.Y);
		RandomTeleportationAttemptSettings settings = new RandomTeleportationAttemptSettings
		{
			avoidLava = true,
			avoidHurtTiles = true,
			attemptsBeforeGivingUp = 1000,
			maximumFallDistanceFromOrignalPoint = 30
		};
		bool canSpawn = false;
		Vector2 vector = player.CheckForGoodTeleportationSpot(ref canSpawn, playerMinX, playerRange, playerMinY, playerRange, settings);
		if (canSpawn)
		{
			return vector;
		}
		return ((Entity)player).Center;
	}

	private static bool TruncateToBiggestWallCluster(Dictionary<Point, Vector2> pointsToEmptyNeighborDist)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		int biggestWallClusterCount = 0;
		HashSet<Point> biggestWallCluster = new HashSet<Point>();
		foreach (KeyValuePair<Point, Vector2> item in pointsToEmptyNeighborDist)
		{
			int wallClusterCount;
			IEnumerable<Point> wallCluster = MiscHelper.GetClusterPositions(item.Key, 400, out wallClusterCount, tileOrWallType: false);
			if (biggestWallClusterCount < wallClusterCount)
			{
				biggestWallClusterCount = wallClusterCount;
				biggestWallCluster = wallCluster.ToHashSet();
			}
		}
		if (biggestWallCluster.Count == 0)
		{
			return false;
		}
		List<Point> pointsToRemove = new List<Point>();
		foreach (Point point in pointsToEmptyNeighborDist.Keys)
		{
			if (!biggestWallCluster.Contains(point))
			{
				pointsToRemove.Add(point);
			}
		}
		foreach (Point point2 in pointsToRemove)
		{
			pointsToEmptyNeighborDist.Remove(point2);
		}
		return true;
	}

	private static Dictionary<Point, Vector2> GetJungleTempleEdgePoints(int minX, int maxX, int minY, int maxY)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Point, Vector2> pointsToEmptyNeighborDist = new Dictionary<Point, Vector2>();
		int wallT = 87;
		ushort tileT = 226;
		for (int x = minX; x < maxX; x++)
		{
			for (int y = minY; y < maxY; y++)
			{
				Tile tile = ((Tilemap)(ref Main.tile))[x, y];
				if (((Tile)(ref tile)).WallType != wallT || (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == tileT))
				{
					continue;
				}
				Vector2 oneOtherWallDir = Vector2.Zero;
				for (int i = -1; i < 2; i++)
				{
					for (int j = -1; j < 2; j++)
					{
						if (Math.Abs(i) != Math.Abs(j))
						{
							Tile tile2 = ((Tilemap)(ref Main.tile))[x + i, y + j];
							if (((Tile)(ref tile2)).WallType != wallT)
							{
								oneOtherWallDir += new Vector2((float)i, (float)j);
							}
						}
					}
				}
				if (!(oneOtherWallDir == Vector2.Zero))
				{
					pointsToEmptyNeighborDist.Add(new Point(x, y), oneOtherWallDir);
				}
			}
		}
		return pointsToEmptyNeighborDist;
	}

	private static List<Point> GetLongestPathMk2(Dictionary<Point, Vector2> pointsToEmptyNeighborDist)
	{
		return new List<Point>();
	}

	private static List<Point> GetLongestPathMk1(Dictionary<Point, Vector2> pointsToEmptyNeighborDist)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		List<Point> orderedPoints = (from pair in pointsToEmptyNeighborDist
			select pair.Key into p
			orderby -p.Y
			select p).ToList();
		List<Point> longestPath = new List<Point>();
		for (int i = 0; i < orderedPoints.Count; i++)
		{
			Point point = orderedPoints[i];
			if (longestPath.Contains(point))
			{
				continue;
			}
			List<Point> path = new List<Point> { point };
			Point currentPoint = point;
			for (int j = i + 1; j < orderedPoints.Count; j++)
			{
				Point nextPoint = orderedPoints[j];
				if (currentPoint.Y - nextPoint.Y > 1)
				{
					break;
				}
				if (Math.Abs(currentPoint.X - nextPoint.X) <= 1)
				{
					path.Add(nextPoint);
					currentPoint = nextPoint;
				}
			}
			if (path.Count > longestPath.Count)
			{
				longestPath = path;
			}
		}
		return longestPath;
	}
}
