using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ThoriumMod.Tiles;
using ThoriumMod.Walls;

namespace ThoriumMod.WorldGeneration.MicroBiomes;

public class BloodChamberPass : GenPass
{
	private readonly Mod mod;

	public const int Room_Width = 77;

	public const int Room_Height = 25;

	public const int Room_Padding = 5;

	public const int Corner_Size = 7;

	public const int Room_Entrance_Height = 5;

	public BloodChamberPass(Mod ourmod)
		: base(ourmod.DisplayName + ": Bat Cave", 1.0)
	{
		mod = ourmod;
	}

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = mod.DisplayName + ": " + ((object)WorldGenerationSystem.BloodChamberText).ToString();
		int Room_Block = ModContent.TileType<BloodstainedSlab>();
		ushort Room_Wall = (ushort)ModContent.WallType<BloodstainedSlabWall>();
		int Real_Width = 87;
		int Real_Height = 35;
		int minX = (int)((float)Main.maxTilesX * 0.25f);
		int maxX = (int)((float)Main.maxTilesX * 0.75f) - Real_Width;
		int minY = (int)GenVars.rockLayer;
		int maxY = Main.maxTilesY - 200 - 100 - Real_Height;
		if (WorldGen.remixWorldGen)
		{
			minY = GenVars.lavaLine;
			maxY = (int)GenVars.rockLayer - Real_Height;
		}
		if (maxY < minY)
		{
			maxY = minY + 10;
		}
		int genAttempts = 1;
		HashSet<int> Bad_Walls = new HashSet<int> { 178, 180, 80, 62, 86, 87, 223, 187, 216 };
		HashSet<int> Bad_Tiles = new HashSet<int> { 5, 314 };
		Rectangle area = default(Rectangle);
		Point leftCavePos = default(Point);
		Point rightCavePos = default(Point);
		for (; genAttempts < 500; genAttempts++)
		{
			int tileX = WorldGen.genRand.Next(minX, maxX);
			int tileY = WorldGen.genRand.Next(minY, maxY);
			tileY = (tileY + WorldGen.genRand.Next(minY, maxY)) / 2;
			bool CanPlace = true;
			((Rectangle)(ref area))._002Ector(tileX, tileY, Real_Width, Real_Height);
			if (!GenVars.structures.CanPlace(area, 0))
			{
				CanPlace = false;
			}
			if (CanPlace)
			{
				for (int i = tileX - 2; i < tileX + Real_Width + 2; i++)
				{
					for (int j = tileY - 2; j < tileY + Real_Height + 2; j++)
					{
						Tile tile = Framing.GetTileSafely(i, j);
						bool specialGrasses = Sets.GrassSpecial[((Tile)(ref tile)).TileType];
						if (WorldGen.notTheBees)
						{
							specialGrasses = false;
						}
						if (Main.wallHouse[((Tile)(ref tile)).WallType] || Main.wallDungeon[((Tile)(ref tile)).WallType] || Bad_Walls.Contains(((Tile)(ref tile)).WallType) || (((Tile)(ref tile)).HasTile && ((Main.tileSolid[((Tile)(ref tile)).TileType] && (Sets.IcesSlush[((Tile)(ref tile)).TileType] || Sets.JungleSpecial[((Tile)(ref tile)).TileType] || specialGrasses)) || Bad_Tiles.Contains(((Tile)(ref tile)).TileType) || !WorldGen.CanKillTile(i, j))))
						{
							CanPlace = false;
							break;
						}
					}
				}
			}
			if (!CanPlace)
			{
				continue;
			}
			try
			{
				((Point)(ref leftCavePos))._002Ector(tileX + 5 - 1, tileY + Real_Height - 5 - 5);
				((Point)(ref rightCavePos))._002Ector(tileX + Real_Width - 5, tileY + Real_Height - 5 - 5);
				int caveXDir = 3;
				float caveYDir = 0f - Utils.NextFloat(WorldGen.genRand, 1f);
				int caveSteps = 10;
				int caveSize = 4;
				for (int k = 0; k < 2; k++)
				{
					WorldGen.digTunnel((double)leftCavePos.X, (double)leftCavePos.Y, (double)(-caveXDir), (double)caveYDir, caveSteps, caveSize, false);
					WorldGen.digTunnel((double)rightCavePos.X, (double)rightCavePos.Y, (double)caveXDir, (double)caveYDir, caveSteps, caveSize, false);
				}
				GenerateBloodChamber(tileX, tileY, Room_Block, Room_Wall, Real_Width, Real_Height);
			}
			catch
			{
			}
			WorldGenerationSystem.BloodChamberBounds = area;
			WorldGenerationSystem.AltarPosition = new Vector2((float)((tileX + Real_Width / 2) * 16 + 8), (float)((tileY + Real_Height - 5 - 1) * 16 + 8));
			GenVars.structures.AddProtectedStructure(area, 0);
			break;
		}
	}

	public static void GenerateBloodChamber(int tileX, int tileY, int Room_Block, ushort Room_Wall, int Real_Width, int Real_Height)
	{
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Real_Width; i++)
		{
			for (int j = 0; j < Real_Height; j++)
			{
				bool In_Entrance_Height = j >= Real_Height - 5 - 5 && j < Real_Height - 5;
				bool Outermost_Wall = i == 0 || i == Real_Width - 1 || j == 0 || j == Real_Height - 1;
				bool Outer_Wall = i == 1 || i == Real_Width - 2 || j == 1 || j == Real_Height - 2;
				bool Wall = i < 5 || i >= Real_Width - 5 || j < 5 || j >= Real_Height - 5;
				bool Corners = !Outermost_Wall && !Outer_Wall && !Wall && (i - 5 + (j - 5) + 1 <= 7 || Real_Width - (i + 5 + 1) + (j - 5) + 1 <= 7);
				bool Room = !Outermost_Wall && !Outer_Wall && !Wall && !Corners;
				if (!In_Entrance_Height && (((!Outermost_Wall || Utils.NextBool(WorldGen.genRand, 3)) && Outermost_Wall) || ((!Outer_Wall || Utils.NextBool(WorldGen.genRand, 10)) && Outer_Wall)))
				{
					continue;
				}
				Tile tile = Framing.GetTileSafely(tileX + i, tileY + j);
				if (((Tile)(ref tile)).HasTile)
				{
					WorldGen.KillTile(tileX + i, tileY + j, false, false, false);
				}
				if (Room_Block >= 0 && !In_Entrance_Height && !Room)
				{
					WorldGen.PlaceTile(tileX + i, tileY + j, Room_Block, true, false, -1, 0);
				}
				if (Corners)
				{
					if (i - 5 + (j - 5) + 1 == 7)
					{
						((Tile)(ref tile)).Slope = (SlopeType)3;
						Room = true;
					}
					else if (Real_Width - (i + 5 + 1) + (j - 5) + 1 == 7)
					{
						((Tile)(ref tile)).Slope = (SlopeType)4;
						Room = true;
					}
				}
				if (Room || (In_Entrance_Height && !Outermost_Wall && !Outer_Wall))
				{
					((Tile)(ref tile)).WallType = Room_Wall;
				}
				((Tile)(ref tile)).LiquidAmount = 0;
				((Tile)(ref tile)).RedWire = false;
			}
		}
		for (int k = tileX + Real_Width / 2 - 4; k < tileX + Real_Width / 2 + 5; k++)
		{
			WorldGen.PlaceTile(k, tileY + Real_Height - 5 - 1, Room_Block, true, false, -1, 0);
		}
		Tile slopeTile = ((Tilemap)(ref Main.tile))[tileX + Real_Width / 2 - 4, tileY + Real_Height - 5 - 1];
		((Tile)(ref slopeTile)).Slope = (SlopeType)2;
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + Real_Width / 2 + 4, tileY + Real_Height - 5 - 1];
		((Tile)(ref slopeTile)).Slope = (SlopeType)1;
		WorldGen.PlaceObject(tileX + Real_Width / 2, tileY + Real_Height - 5 - 2, ModContent.TileType<BloodAltar>(), false, 0, 0, -1, -1);
		int choice = Main.rand.Next(24);
		int choice2 = Main.rand.Next(24);
		WorldGen.PlaceObject(tileX + 5 + 15 + 3, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 15 + 6, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 15 + 12, tileY + Real_Height - 5 - 1, 186, false, choice, 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 15 - 4, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 15 - 7, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 15 - 10, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 5, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 8, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 12, tileY + Real_Height - 5 - 1, 186, false, choice2, 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 + 3, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 + 6, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 + 9, tileY + Real_Height - 5 - 1, ModContent.TileType<BatPot>(), false, Main.rand.Next(1, 3), 0, -1, -1);
		int choice3 = Main.rand.Next(15, 19);
		int choice4 = Main.rand.Next(15, 19);
		int choice5 = Main.rand.Next(44, 47);
		int choice6 = Main.rand.Next(44, 47);
		if (choice3 == choice4)
		{
			choice3 = Main.rand.Next(15, 19);
		}
		if (choice5 == choice6)
		{
			choice5 = Main.rand.Next(44, 46);
		}
		if (choice5 != 46)
		{
			WorldGen.PlaceObject(tileX + 5 + 15 + 13, tileY + Real_Height - 5 - 10, 240, false, choice5, 0, -1, -1);
		}
		else
		{
			WorldGen.PlaceObject(tileX + 5 + 15 + 13, tileY + Real_Height - 5 - 10, ModContent.TileType<BloodSplatterTile>(), false, Main.rand.Next(BloodSplatterTile.StyleCount), 0, -1, -1);
		}
		if (choice6 != 46)
		{
			WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 14, tileY + Real_Height - 5 - 10, 240, false, choice6, 0, -1, -1);
		}
		else
		{
			WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 14, tileY + Real_Height - 5 - 10, ModContent.TileType<BloodSplatterTile>(), false, Main.rand.Next(BloodSplatterTile.StyleCount), 0, -1, -1);
		}
		WorldGen.PlaceObject(tileX + 5 + 15 + 2, tileY + Real_Height - 5 - 8, 240, false, choice3, 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 3, tileY + Real_Height - 5 - 8, 240, false, choice4, 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 15, tileY + Real_Height - 5 - 1, 215, false, 2, 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 1, tileY + Real_Height - 5 - 1, 215, false, 2, 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 15, tileY + Real_Height - 5 - 1, 215, false, 2, 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 15 - 1, tileY + Real_Height - 5 - 1, 215, false, 2, 0, -1, -1);
		for (int z = 0; z <= 62; z++)
		{
			if (z != 11 && z != 12 && z != 13 && z != 30 && z != 31 && z != 32 && z != 49 && z != 50 && z != 51)
			{
				WorldGen.PlaceObject(tileX + 5 + 7 + z, tileY + 5, ModContent.TileType<BloodDropTile>(), false, 0, 0, -1, -1);
			}
		}
		WorldGen.PlaceObject(tileX + Real_Width / 2, tileY + 5, 34, false, 32, 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 + 7 + 12, tileY + 5, 34, false, 32, 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 7 - 12 - 1, tileY + 5, 34, false, 32, 0, -1, -1);
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + 5 + 3, tileY + 5 + 4 - 1];
		((Tile)(ref slopeTile)).Slope = (SlopeType)0;
		WorldGen.PlaceObject(tileX + 5 + 3, tileY + 5 + 4, 42, false, 32, 0, -1, -1);
		slopeTile = ((Tilemap)(ref Main.tile))[tileX + Real_Width - 5 - 1 - 3, tileY + 5 + 4 - 1];
		((Tile)(ref slopeTile)).Slope = (SlopeType)0;
		WorldGen.PlaceObject(tileX + Real_Width - 5 - 3 - 1, tileY + 5 + 4, 42, false, 32, 0, -1, -1);
		WorldGen.PlaceObject(tileX + 5 - 1, tileY + Real_Height - 5 - 5, 388, false, 0, 0, -1, -1);
		WorldGen.PlaceObject(tileX + Real_Width - 5, tileY + Real_Height - 5 - 5, 388, false, 0, 0, -1, -1);
	}
}
