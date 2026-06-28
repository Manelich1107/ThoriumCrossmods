using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.TransformItems;
using ThoriumMod.Tiles;
using ThoriumMod.Walls;

namespace ThoriumMod.WorldGeneration.MicroBiomes;

public class ScarletChestPlatformPass : GenPass
{
	private readonly Mod mod;

	public ScarletChestPlatformPass(Mod ourmod)
		: base(ourmod.DisplayName + ": Hot Loot", 1.0)
	{
		mod = ourmod;
	}

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = mod.DisplayName + ": " + ((object)WorldGenerationSystem.ShrinesAndLootText).ToString();
		int minX = 50;
		int minY = GenVars.lavaLine - 70;
		int maxX = Main.maxTilesX - 49;
		int maxY = Main.maxTilesY - 200;
		int chestAmount = 1 + (int)((float)((maxX - minX) * (maxY - minY)) * 1E-05f);
		int chestStep = 0;
		int itemChoise = 0;
		int genAttempts = 0;
		if (WorldGen.remixWorldGen)
		{
			minY = GenVars.lavaLine - 70;
			maxY = (int)GenVars.rockLayer - 50;
		}
		if (maxY < minY)
		{
			maxY = minY + 20;
		}
		HashSet<int> badWalls = new HashSet<int> { 178, 87, 86, 180, 80, 62 };
		List<int> rareItems = new List<int>
		{
			ModContent.ItemType<MixTape>(),
			ModContent.ItemType<LootRang>(),
			ModContent.ItemType<MagmaCharm>(),
			ModContent.ItemType<SpringSteps>(),
			ModContent.ItemType<DeepStaff>(),
			ModContent.ItemType<MagmaLocket>(),
			ModContent.ItemType<SpringHook>(),
			906
		};
		List<int> rareItems2 = new List<int>(rareItems);
		List<int> rings = ThoriumCacheHandler.GemRings;
		List<int> rings2 = new List<int>(rings);
		while (chestStep < chestAmount)
		{
			int tileX = WorldGen.genRand.Next(minX, maxX);
			int tileY = WorldGen.genRand.Next(minY, maxY);
			Tile tile = ((Tilemap)(ref Main.tile))[tileX, tileY];
			if (!((Tile)(ref tile)).HasTile && !Main.wallHouse[((Tile)(ref tile)).WallType] && !Main.wallDungeon[((Tile)(ref tile)).WallType] && !badWalls.Contains(((Tile)(ref tile)).WallType) && ScarletChestPlatform(tileX, tileY, minY - 20, out var chest))
			{
				if (rareItems2.Count == 0)
				{
					rareItems2 = new List<int>(rareItems);
				}
				if (rings2.Count == 0)
				{
					rings2 = new List<int>(rings);
				}
				int rare = WorldGen.genRand.Next(rareItems2.Count);
				int ring = WorldGen.genRand.Next(rings2.Count);
				chest.item[0].SetDefaults(rareItems2[rare]);
				chest.item[0].Prefix(-1);
				chest.item[1].SetDefaults(ModContent.ItemType<RingofUnity>());
				chest.item[1].Prefix(-1);
				chest.item[2].SetDefaults(rings2[ring]);
				chest.item[2].Prefix(-1);
				rareItems2.RemoveAt(rare);
				rings2.RemoveAt(ring);
				itemChoise++;
			}
			else if (++genAttempts <= 100)
			{
				continue;
			}
			chestStep++;
			progress.Set((double)((float)chestStep / (float)chestAmount));
			genAttempts = 0;
		}
	}

	public static bool ScarletChestPlatform(int x, int y, int highestY, out Chest chest)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		chest = null;
		int chestY = y;
		Tile val;
		while (true)
		{
			val = ((Tilemap)(ref Main.tile))[x, chestY];
			if (((Tile)(ref val)).LiquidAmount <= 0)
			{
				break;
			}
			chestY--;
			val = ((Tilemap)(ref Main.tile))[x, chestY];
			if (((Tile)(ref val)).HasTile || chestY < highestY)
			{
				return false;
			}
		}
		if (Chest.NearOtherChests(x, chestY))
		{
			return false;
		}
		Rectangle area = default(Rectangle);
		((Rectangle)(ref area))._002Ector(x - 3, chestY - 2, 8, 7);
		if (!GenVars.structures.CanPlace(area, 0))
		{
			return false;
		}
		HashSet<int> breakable = new HashSet<int> { 51, 61, 74, 233, 69, 62, 82, 227, 184, 165 };
		for (int i = x - 3; i < x + 5; i++)
		{
			for (int j = chestY - 2; j < chestY + 5; j++)
			{
				val = ((Tilemap)(ref Main.tile))[i, j];
				if (!((Tile)(ref val)).HasTile)
				{
					continue;
				}
				bool[] breakableWhenPlacing = Sets.BreakableWhenPlacing;
				val = ((Tilemap)(ref Main.tile))[i, j];
				if (!breakableWhenPlacing[((Tile)(ref val)).TileType])
				{
					val = ((Tilemap)(ref Main.tile))[i, j];
					if (!breakable.Contains(((Tile)(ref val)).TileType))
					{
						return false;
					}
				}
			}
		}
		int floorY = chestY + 4;
		while (true)
		{
			val = ((Tilemap)(ref Main.tile))[x, floorY];
			if (((Tile)(ref val)).LiquidAmount != 0 || WorldGen.SolidTile3(x, floorY))
			{
				val = ((Tilemap)(ref Main.tile))[x + 1, floorY];
				if (((Tile)(ref val)).LiquidAmount != 0 || WorldGen.SolidTile3(x + 1, floorY))
				{
					break;
				}
			}
			floorY++;
			if (floorY > Main.maxTilesY - 200 || floorY - (chestY + 4) > 14)
			{
				return false;
			}
		}
		for (int k = x; k < x + 2; k++)
		{
			for (int l = chestY - 1; l < chestY + 2; l++)
			{
				val = ((Tilemap)(ref Main.tile))[k, l];
				if (((Tile)(ref val)).HasTile)
				{
					WorldGen.KillTile(k, l, false, false, false);
				}
				if (l == chestY + 1)
				{
					WorldGen.PlaceTile(k, l, (int)(ushort)ModContent.TileType<ScarletChestPlatform>(), true, false, -1, 0);
				}
			}
		}
		for (int m = x - 2; m < x + 4; m++)
		{
			for (int n = chestY + 1; n < chestY + 4; n++)
			{
				if (n != chestY + 1 || (m != x && m != x + 1))
				{
					val = ((Tilemap)(ref Main.tile))[m, n];
					if (((Tile)(ref val)).HasTile)
					{
						WorldGen.KillTile(m, n, false, false, false);
					}
					if (n != chestY + 3 || (n == chestY + 3 && m > x - 2 && m < x + 3))
					{
						WorldGen.PlaceTile(m, n, (int)(ushort)ModContent.TileType<ScarletChestPlatform>(), true, false, -1, 0);
					}
				}
			}
		}
		Tile slopeTile = ((Tilemap)(ref Main.tile))[x - 2, chestY + 2];
		((Tile)(ref slopeTile)).Slope = (SlopeType)4;
		slopeTile = ((Tilemap)(ref Main.tile))[x - 1, chestY + 3];
		((Tile)(ref slopeTile)).Slope = (SlopeType)4;
		slopeTile = ((Tilemap)(ref Main.tile))[x + 3, chestY + 2];
		((Tile)(ref slopeTile)).Slope = (SlopeType)3;
		slopeTile = ((Tilemap)(ref Main.tile))[x + 2, chestY + 3];
		((Tile)(ref slopeTile)).Slope = (SlopeType)3;
		if (floorY > chestY + 4)
		{
			for (int num = chestY + 4; num < floorY + 1; num++)
			{
				for (int num2 = x; num2 < x + 2; num2++)
				{
					val = ((Tilemap)(ref Main.tile))[num2, num];
					if (((Tile)(ref val)).WallType == 0)
					{
						WorldGen.PlaceWall(num2, num, (int)(ushort)ModContent.WallType<ScarletWall>(), true);
					}
				}
			}
		}
		chest = WorldGenerationSystem.AddChestWithDefaultLoot(x + 1, chestY + 1, (ushort)ModContent.TileType<ScarletChest>(), 3u);
		if (chest == null)
		{
			WorldGen.KillTile(x, chestY + 1, false, false, false);
			WorldGen.KillTile(x + 1, chestY + 1, false, false, false);
			return false;
		}
		GenVars.structures.AddProtectedStructure(area, 2);
		return true;
	}
}
