using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ThoriumMod.Tiles;
using ThoriumMod.Walls;

namespace ThoriumMod.WorldGeneration.MicroBiomes;

public class GemCavesPass : GenPass
{
	private readonly Mod mod;

	private const int gemCount = 8;

	private static bool[] gems = new bool[8];

	public static readonly string noticeForModders = "This acts as a REPLACEMENT for the vanilla 'Gem Caves' pass, hence why it has the same name.";

	public GemCavesPass(Mod ourmod)
		: base("Gem Caves", 36.01430130004883)
	{
		mod = ourmod;
	}

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		if (WorldGen.notTheBees)
		{
			return;
		}
		progress.Message = Language.GetTextValue("LegacyWorldGen.62");
		int gemCaveSize = 300;
		int gemCaveAmount = (int)((double)Main.maxTilesX * 0.003);
		WorldGen.maxTileCount = gemCaveSize;
		for (int i = 0; i < gemCaveAmount; i++)
		{
			progress.Set((double)((float)i / (float)gemCaveAmount));
			int genAttempts = 0;
			int x = WorldGen.genRand.Next(200, Main.maxTilesX - 200);
			int y = WorldGen.genRand.Next((int)Main.rockLayer + 30, Main.maxTilesY - 230);
			if (WorldGen.remixWorldGen)
			{
				y = WorldGen.genRand.Next((int)Main.worldSurface + 30, (int)Main.rockLayer - 30);
			}
			int tileAmount = WorldGen.countTiles(x, y, false, false);
			while ((tileAmount >= gemCaveSize || tileAmount < 50 || WorldGen.lavaCount > 0 || WorldGen.iceCount > 0 || WorldGen.rockCount == 0) && genAttempts < 1000)
			{
				genAttempts++;
				x = WorldGen.genRand.Next(200, Main.maxTilesX - 200);
				y = WorldGen.genRand.Next((int)Main.rockLayer + 30, Main.maxTilesY - 230);
				if (WorldGen.remixWorldGen)
				{
					y = WorldGen.genRand.Next((int)Main.worldSurface + 30, (int)Main.rockLayer - 30);
				}
				tileAmount = WorldGen.countTiles(x, y, false, false);
			}
			if (genAttempts < 1000 && WorldGen.InWorld(x, y, 0))
			{
				GemCave(x, y);
			}
		}
	}

	public void GemCave(int x, int y)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> Gemmable = new HashSet<int> { 0, 1, 40, 59, 60, 70, 147, 161 };
		WorldGen.countTiles(x, y, false, false);
		gems = new bool[8];
		gems[WorldGen.genRand.Next(8)] = true;
		for (int i = 0; i < 8; i++)
		{
			if (Utils.NextBool(WorldGen.genRand, 8))
			{
				gems[i] = true;
			}
		}
		List<Point> list = new List<Point>();
		List<Point> list2 = new List<Point>();
		HashSet<Point> hashSet = new HashSet<Point>();
		list2.Add(new Point(x, y));
		Point tCoords2 = default(Point);
		while (list2.Count > 0)
		{
			list.Clear();
			list.AddRange(list2);
			list2.Clear();
			while (list.Count > 0)
			{
				Point tCoords = list[0];
				if (!WorldGen.InWorld(tCoords.X, tCoords.Y, 1))
				{
					list.Remove(tCoords);
					continue;
				}
				hashSet.Add(tCoords);
				list.Remove(tCoords);
				Tile tile = Framing.GetTileSafely(tCoords);
				if (WorldGen.SolidTile(tile) || ((Tile)(ref tile)).WallType != 0)
				{
					if (((Tile)(ref tile)).HasTile)
					{
						if (Gemmable.Contains(((Tile)(ref tile)).TileType))
						{
							((Tile)(ref tile)).TileType = RandGemOre();
						}
						tile = Framing.GetTileSafely(tCoords.X - 1, tCoords.Y);
						if (Gemmable.Contains(((Tile)(ref tile)).TileType))
						{
							((Tile)(ref tile)).TileType = RandGemOre();
						}
						tile = Framing.GetTileSafely(tCoords.X + 1, tCoords.Y);
						if (Gemmable.Contains(((Tile)(ref tile)).TileType))
						{
							((Tile)(ref tile)).TileType = RandGemOre();
						}
						tile = Framing.GetTileSafely(tCoords.X, tCoords.Y - 1);
						if (Gemmable.Contains(((Tile)(ref tile)).TileType))
						{
							((Tile)(ref tile)).TileType = RandGemOre();
						}
						tile = Framing.GetTileSafely(tCoords.X, tCoords.Y + 1);
						if (Gemmable.Contains(((Tile)(ref tile)).TileType))
						{
							((Tile)(ref tile)).TileType = RandGemOre();
						}
					}
					continue;
				}
				((Tile)(ref tile)).WallType = RandGemOreWall();
				if (!((Tile)(ref tile)).HasTile && Utils.NextBool(WorldGen.genRand))
				{
					int style = RandGem();
					if (style < 6 || TileLoader.CanPlace(tCoords.X, tCoords.Y, ModContent.TileType<PlacedGem>()))
					{
						WorldGen.PlaceTile(tCoords.X, tCoords.Y, (style < 6) ? 178 : ModContent.TileType<PlacedGem>(), true, false, -1, (style < 6) ? style : 0);
						if (style >= 6)
						{
							Tile val = ((Tilemap)(ref Main.tile))[tCoords.X, tCoords.Y];
							((Tile)(ref val)).TileFrameX = (short)((style - 6) * 18);
						}
					}
				}
				((Point)(ref tCoords2))._002Ector(tCoords.X - 1, tCoords.Y);
				if (!hashSet.Contains(tCoords2))
				{
					list2.Add(tCoords2);
				}
				((Point)(ref tCoords2))._002Ector(tCoords.X + 1, tCoords.Y);
				if (!hashSet.Contains(tCoords2))
				{
					list2.Add(tCoords2);
				}
				((Point)(ref tCoords2))._002Ector(tCoords.X, tCoords.Y - 1);
				if (!hashSet.Contains(tCoords2))
				{
					list2.Add(tCoords2);
				}
				((Point)(ref tCoords2))._002Ector(tCoords.X, tCoords.Y + 1);
				if (!hashSet.Contains(tCoords2))
				{
					list2.Add(tCoords2);
				}
			}
		}
	}

	private ushort RandGemOre()
	{
		if (!Utils.NextBool(WorldGen.genRand, 20))
		{
			return 1;
		}
		int result = RandGem();
		return (ushort)(result switch
		{
			6 => (uint)ModContent.TileType<Opal>(), 
			7 => (uint)ModContent.TileType<Aquamarine>(), 
			_ => (uint)(63 + result), 
		});
	}

	private ushort RandGemOreWall()
	{
		int result = RandGem();
		return (ushort)(result switch
		{
			6 => (uint)ModContent.WallType<OpalWall>(), 
			7 => (uint)ModContent.WallType<AquamarineWall>(), 
			_ => (uint)(48 + result), 
		});
	}

	private int RandGem()
	{
		int result = WorldGen.genRand.Next(8);
		while (!gems[result])
		{
			result = WorldGen.genRand.Next(8);
		}
		return result;
	}
}
