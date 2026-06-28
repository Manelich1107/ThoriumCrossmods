using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace ThoriumMod.WorldGeneration.Graveyard;

public class GraveyardCleanupPass : GenPass
{
	private readonly Mod mod;

	public GraveyardCleanupPass(Mod ourmod)
		: base(ourmod.DisplayName + ": Graveyard Cleanup", 1.0)
	{
		mod = ourmod;
	}

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = mod.DisplayName + ": " + ((object)WorldGenerationSystem.GraveyardCleanupText).ToString();
		Rectangle bounds = WorldGenerationSystem.GraveyardBounds;
		if (!(bounds == WorldGenerationSystem.BoundsDefault))
		{
			CutTrees(WorldGen.genRand, bounds);
		}
	}

	public static void CutTrees(UnifiedRandom rand, Rectangle bounds)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> validTreeTypes = new HashSet<int> { 5, 596, 616 };
		for (int x = ((Rectangle)(ref bounds)).Left; x < ((Rectangle)(ref bounds)).Right; x++)
		{
			for (int y = ((Rectangle)(ref bounds)).Top; y < ((Rectangle)(ref bounds)).Bottom; y++)
			{
				if (!WorldGen.InWorld(x, y, 0))
				{
					continue;
				}
				Tile groundTile = ((Tilemap)(ref Main.tile))[x, y];
				if (!((Tile)(ref groundTile)).HasTile || !Main.tileSolid[((Tile)(ref groundTile)).TileType])
				{
					continue;
				}
				int treeHeight = 0;
				int treeHeightMax = (int)MathHelper.Clamp((float)rand.Next(4, 12), 4f, 8f);
				int checkY = y - 1;
				while (treeHeight < treeHeightMax && WorldGen.InWorld(x, checkY, 0))
				{
					Tile val = ((Tilemap)(ref Main.tile))[x, checkY];
					if (!validTreeTypes.Contains(((Tile)(ref val)).TileType))
					{
						break;
					}
					treeHeight++;
					checkY--;
				}
				if (treeHeight >= treeHeightMax)
				{
					WorldGen.KillTile(x, checkY, false, false, false);
				}
			}
		}
	}
}
