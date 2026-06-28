using Terraria;
using Terraria.GameContent.Events;
using Terraria.ModLoader;

namespace ThoriumMod.Utilities;

internal class SpawnInfoUtils
{
	public static bool AboveSurface(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		int y = spawnInfo.SpawnTileY;
		bool aboveSurface = (double)y < Main.worldSurface;
		if (Main.remixWorld && (double)y > Main.rockLayer - 20.0)
		{
			if (y <= Main.maxTilesY - 190 && !Utils.NextBool(Main.rand, 3))
			{
				aboveSurface = true;
			}
			else if ((Main.bloodMoon || (Main.eclipse && Main.dayTime)) && DontDigUpStartingIsland(spawnInfo))
			{
				aboveSurface = true;
			}
		}
		return aboveSurface;
	}

	public static bool BelowSurface(NPCSpawnInfo spawnInfo, bool ignoreNoDungeonCheck = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!AboveSurface(spawnInfo))
		{
			if (!ignoreNoDungeonCheck)
			{
				return !InDungeon(spawnInfo);
			}
			return true;
		}
		return false;
	}

	public static bool InCaverns(NPCSpawnInfo spawnInfo, bool ignoreNoDungeonCheck = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		bool belowRockLayer = (double)spawnInfo.SpawnTileY >= Main.rockLayer && spawnInfo.SpawnTileY <= Main.UnderworldLayer;
		if (Main.remixWorld)
		{
			belowRockLayer = (double)spawnInfo.SpawnTileY > Main.worldSurface && (double)spawnInfo.SpawnTileY < Main.rockLayer;
		}
		return BelowSurface(spawnInfo, ignoreNoDungeonCheck) && belowRockLayer;
	}

	public static bool InDungeon(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return spawnInfo.Player.ZoneDungeon;
	}

	public static bool NoInvasion(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!spawnInfo.Invasion && (!DD2Event.Ongoing || !spawnInfo.Player.ZoneOldOneArmy) && ((!Main.pumpkinMoon && !Main.snowMoon) || BelowSurface(spawnInfo) || Main.dayTime))
		{
			if (Main.eclipse && !BelowSurface(spawnInfo))
			{
				return !Main.dayTime;
			}
			return true;
		}
		return false;
	}

	public static bool NormalSpawn(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!spawnInfo.PlayerInTown)
		{
			return NoInvasion(spawnInfo);
		}
		return false;
	}

	public static bool DontDigUpStartingIsland(NPCSpawnInfo spawnInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (Main.remixWorld)
		{
			return DontDigUpStartingIslandPosition(spawnInfo.SpawnTileX);
		}
		return false;
	}

	public static bool DontDigUpStartingIslandPosition(int x)
	{
		if ((float)x > (float)Main.maxTilesX * 0.38f + 50f)
		{
			return (float)x < (float)Main.maxTilesX * 0.62f;
		}
		return false;
	}

	public static bool NoBiome(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Player player = spawnInfo.Player;
		if (!player.ZoneJungle && !player.ZoneDungeon && !player.ZoneCorrupt && !player.ZoneCrimson && !player.ZoneHallow && !player.ZoneSnow)
		{
			return !player.ZoneUndergroundDesert;
		}
		return false;
	}

	public static bool NoZoneAllowWater(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!spawnInfo.Sky && !spawnInfo.Player.ZoneMeteor)
		{
			return !spawnInfo.SpiderCave;
		}
		return false;
	}

	public static bool NoZone(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (NoZoneAllowWater(spawnInfo))
		{
			return !spawnInfo.Water;
		}
		return false;
	}

	public static bool NoZoneNormalSpawn(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (NormalSpawn(spawnInfo))
		{
			return NoZone(spawnInfo);
		}
		return false;
	}

	public static bool NoZoneNormalSpawnAllowWater(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (NormalSpawn(spawnInfo))
		{
			return NoZoneAllowWater(spawnInfo);
		}
		return false;
	}

	public static bool NoBiomeNormalSpawn(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (NormalSpawn(spawnInfo) && NoBiome(spawnInfo))
		{
			return NoZone(spawnInfo);
		}
		return false;
	}

	public static bool GemCritterSpawn(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (!spawnInfo.PlayerInTown || AboveSurface(spawnInfo) || !NoInvasion(spawnInfo))
		{
			return false;
		}
		bool belowRockLayer = (double)spawnInfo.SpawnTileY >= Main.rockLayer;
		if (Main.remixWorld)
		{
			belowRockLayer = (double)spawnInfo.SpawnTileY > Main.worldSurface && (double)spawnInfo.SpawnTileY < Main.rockLayer;
		}
		if (Main.raining && spawnInfo.SpawnTileY <= Main.UnderworldLayer && belowRockLayer && Utils.NextBool(Main.rand, 5))
		{
			return true;
		}
		if (spawnInfo.SpawnTileY > Main.UnderworldLayer)
		{
			if (Main.remixWorld && ((Entity)spawnInfo.Player).Center.X / 16f > (float)Main.maxTilesX * 0.39f + 50f && ((Entity)spawnInfo.Player).Center.X / 16f < (float)Main.maxTilesX * 0.61f)
			{
				return Utils.NextBool(Main.rand, 2);
			}
			return false;
		}
		if (Main.remixWorld)
		{
			if ((double)spawnInfo.SpawnTileY < Main.rockLayer && (double)spawnInfo.SpawnTileY > Main.worldSurface)
			{
				return Utils.NextBool(Main.rand, 5);
			}
			return false;
		}
		if ((double)spawnInfo.SpawnTileY >= Main.rockLayer && spawnInfo.SpawnTileY <= Main.UnderworldLayer)
		{
			return Utils.NextBool(Main.rand, 5);
		}
		return false;
	}
}
