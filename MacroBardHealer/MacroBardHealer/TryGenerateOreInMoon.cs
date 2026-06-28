using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MacroBardHealer.Tiles;
using Macrocosm.Common.Utils;
using Macrocosm.Content.Tiles.Blocks.Terrain;
using Macrocosm.Content.Tiles.Ores;
using Terraria;
using Terraria.ModLoader;

namespace MacroBardHealer;

public class TryGenerateOreInMoon : ModSystem
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static hook_TileRunner _003C_003E9__4_0;

		internal void _003CLoad_003Eb__4_0(orig_TileRunner orig, int x, int y, double strength, int steps, int tileType, bool b1, double d1, double d2, bool b2, bool b3, int i)
		{
			if (anyMoonOre.Contains(tileType) && !generatedMoonOres)
			{
				generateNewMoonOres();
			}
			orig.Invoke(x, y, strength, steps, tileType, b1, d1, d2, b2, b3, i);
		}
	}

	private static int protolithType = 0;

	private static List<int> anyMoonOre = new List<int>();

	private static bool generatedMoonOres = false;

	public override void AddRecipes()
	{
		Mod macro = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("Macrocosm", ref macro) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			Recipe.Create(macro.Find<ModItem>("Coal").Type, 3).AddIngredient(thorium.Find<ModItem>("SmoothCoal").Type, 1).Register();
			Recipe.Create(thorium.Find<ModItem>("SteelDrum").Type, 1).AddIngredient(macro.Find<ModItem>("SteelBar").Type, 16).AddTile(16)
				.Register();
		}
	}

	public override void Load()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__4_0;
		if (obj == null)
		{
			hook_TileRunner val = delegate(orig_TileRunner orig, int x, int y, double strength, int steps, int tileType, bool b1, double d1, double d2, bool b2, bool b3, int i)
			{
				if (anyMoonOre.Contains(tileType) && !generatedMoonOres)
				{
					generateNewMoonOres();
				}
				orig.Invoke(x, y, strength, steps, tileType, b1, d1, d2, b2, b3, i);
			};
			_003C_003Ec._003C_003E9__4_0 = val;
			obj = (object)val;
		}
		On_WorldGen.TileRunner += (hook_TileRunner)obj;
	}

	private static void generateNewMoonOres()
	{
		if (!generatedMoonOres)
		{
			Utility.GenerateOre(ModContent.TileType<AsclepiteOre>(), 0.0001, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(5, 9), protolithType);
			Utility.GenerateOre(ModContent.TileType<ApolliumOre>(), 0.0001, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(5, 9), protolithType);
			Utility.GenerateOre(ModContent.TileType<TyphiumOre>(), 0.0001, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(5, 9), protolithType);
			generatedMoonOres = true;
		}
	}

	public override void Unload()
	{
		generatedMoonOres = false;
		anyMoonOre.Clear();
	}

	public override void PostSetupContent()
	{
		generatedMoonOres = false;
		protolithType = ModContent.TileType<Protolith>();
		anyMoonOre.Add(ModContent.TileType<SeleniteOre>());
		anyMoonOre.Add(ModContent.TileType<ArtemiteOre>());
		anyMoonOre.Add(ModContent.TileType<ChandriumOre>());
		anyMoonOre.Add(ModContent.TileType<DianiteOre>());
	}

	public override void ClearWorld()
	{
		generatedMoonOres = false;
	}

	public override void OnWorldUnload()
	{
		generatedMoonOres = false;
	}
}
