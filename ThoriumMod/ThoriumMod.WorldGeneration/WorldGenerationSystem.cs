using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using Terraria.WorldBuilding;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Coral;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.RangedItems;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;
using ThoriumMod.WorldGeneration.Depths;
using ThoriumMod.WorldGeneration.Graveyard;
using ThoriumMod.WorldGeneration.MicroBiomes;

namespace ThoriumMod.WorldGeneration;

public class WorldGenerationSystem : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_SetupStatueList _003C0_003E__SetupStatueList;

		public static WorldGenLegacyMethod _003C1_003E__ThoriumOres;

		public static WorldGenLegacyMethod _003C2_003E__GenerateGemOres;

		public static WorldGenLegacyMethod _003C3_003E__RandomGems;

		public static WorldGenLegacyMethod _003C4_003E__AddTempleStatue;

		public static WorldGenLegacyMethod _003C5_003E__GemPiles;

		public static WorldGenLegacyMethod _003C6_003E__GenerateBiomeChests;

		public static WorldGenLegacyMethod _003C7_003E__GenerateExtraLoot;

		public static Func<int, IList<Chest>> _003C8_003E__GenerateDungeonChest;

		public static Func<int, IList<Chest>> _003C9_003E__GenerateShadowChest;

		public static Func<int, string> _003C10_003E__GetItemNameValue;
	}

	public static readonly Vector2 AltarPositionDefault = -Vector2.One;

	public static Vector2 AltarPosition = AltarPositionDefault;

	public static readonly Rectangle BoundsDefault = Rectangle.Empty;

	public static Rectangle BloodChamberBounds = BoundsDefault;

	public static Rectangle AquaticDepthsBounds = BoundsDefault;

	public static Rectangle GraveyardBounds = BoundsDefault;

	public static readonly int RemnantsNoOreInMapEdgesZone = 350;

	public static readonly int RemnantsNoOreInHellZone = 200;

	public static readonly Vector2 NewBeginningsGraveRobberSpawnPosDefault = -Vector2.One;

	public static Vector2 NewBeginningsGraveRobberSpawnPos = NewBeginningsGraveRobberSpawnPosDefault;

	public static Dictionary<ChestStyle, HashSet<Chest>> ChestsWithNewItems = new Dictionary<ChestStyle, HashSet<Chest>>();

	public static bool HasAltar => AltarPosition != AltarPositionDefault;

	public static bool RemnantsEnabled { get; private set; }

	public static bool HasGraveRobberSpawn => NewBeginningsGraveRobberSpawnPos != NewBeginningsGraveRobberSpawnPosDefault;

	public static LocalizedText PlacingTempleStatuesText { get; private set; }

	public static LocalizedText GeneratingExtraLootText { get; private set; }

	public static LocalizedText BiomeChestsText { get; private set; }

	public static LocalizedText ShrinesAndLootText { get; private set; }

	public static LocalizedText GraveyardText { get; private set; }

	public static LocalizedText GraveyardCleanupText { get; private set; }

	public static LocalizedText BloodChamberText { get; private set; }

	/// <summary>
	/// Set to true to get some basic logging for chest loot placement and statistics
	/// </summary>
	private static bool ChestDebugging => false;

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__SetupStatueList;
		if (obj == null)
		{
			hook_SetupStatueList val = SetupStatueList;
			_003C_003EO._003C0_003E__SetupStatueList = val;
			obj = (object)val;
		}
		On_WorldGen.SetupStatueList += (hook_SetupStatueList)obj;
		RemnantsEnabled = ModLoader.HasMod("Remnants");
		string category = "WorldGen.Progress.";
		if (PlacingTempleStatuesText == null)
		{
			PlacingTempleStatuesText = ((ModType)this).Mod.GetLocalization(category + "PlacingTempleStatues", (Func<string>)null);
		}
		if (GeneratingExtraLootText == null)
		{
			GeneratingExtraLootText = ((ModType)this).Mod.GetLocalization(category + "GeneratingExtraLoot", (Func<string>)null);
		}
		if (BiomeChestsText == null)
		{
			BiomeChestsText = ((ModType)this).Mod.GetLocalization(category + "BiomeChests", (Func<string>)null);
		}
		if (ShrinesAndLootText == null)
		{
			ShrinesAndLootText = ((ModType)this).Mod.GetLocalization(category + "ShrinesAndLoot", (Func<string>)null);
		}
		if (GraveyardText == null)
		{
			GraveyardText = ((ModType)this).Mod.GetLocalization(category + "Graveyard", (Func<string>)null);
		}
		if (GraveyardCleanupText == null)
		{
			GraveyardCleanupText = ((ModType)this).Mod.GetLocalization(category + "GraveyardCleanup", (Func<string>)null);
		}
		if (BloodChamberText == null)
		{
			BloodChamberText = ((ModType)this).Mod.GetLocalization(category + "BloodChamber", (Func<string>)null);
		}
	}

	public override void Unload()
	{
		RemnantsEnabled = false;
	}

	public override void PostWorldLoad()
	{
		TagCompound tag = ThoriumWorld.LoadedTag;
		if (tag != null)
		{
			LoadPossiblyOldWorldData(tag);
		}
	}

	private static void SetupStatueList(orig_SetupStatueList orig)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		orig.Invoke();
		int startIndex = GenVars.statueList.Length;
		(int, bool, ushort)[] statueTypesToAdd = new(int, bool, ushort)[1] { (ModContent.TileType<Statues>(), true, 0) };
		Array.Resize(ref GenVars.statueList, GenVars.statueList.Length + statueTypesToAdd.Length);
		for (int i = 0; i < statueTypesToAdd.Length; i++)
		{
			int arrayIndex = startIndex + i;
			var (statueType, shouldBeWired, placeStyle) = statueTypesToAdd[i];
			GenVars.statueList[arrayIndex] = new Point16(statueType, (int)placeStyle);
			if (shouldBeWired)
			{
				GenVars.StatuesWithTraps.Add(arrayIndex);
			}
		}
	}

	public override void ClearWorld()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		AltarPosition = AltarPositionDefault;
		BloodChamberBounds = BoundsDefault;
		AquaticDepthsBounds = BoundsDefault;
		GraveyardBounds = BoundsDefault;
		NewBeginningsGraveRobberSpawnPos = NewBeginningsGraveRobberSpawnPosDefault;
	}

	public override void SaveWorldData(TagCompound tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		TagCompound val = new TagCompound();
		val.Add("AltarPosition", (object)AltarPosition);
		val.Add("BloodChamberBounds", (object)BloodChamberBounds);
		val.Add("AquaticDepthsBounds", (object)AquaticDepthsBounds);
		val.Add("GraveyardBounds", (object)GraveyardBounds);
		val.Add("NewBeginningsGraveRobberSpawnPos", (object)NewBeginningsGraveRobberSpawnPos);
		foreach (KeyValuePair<string, object> pair in val)
		{
			tag.Add(pair.Key, pair.Value);
		}
	}

	private static void LoadPossiblyOldWorldData(TagCompound tag)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (tag.ContainsKey("AltarPosition"))
		{
			AltarPosition = tag.Get<Vector2>("AltarPosition");
		}
		if (tag.ContainsKey("BloodChamberBounds"))
		{
			BloodChamberBounds = tag.Get<Rectangle>("BloodChamberBounds");
		}
		if (tag.ContainsKey("AquaticDepthsBounds"))
		{
			AquaticDepthsBounds = tag.Get<Rectangle>("AquaticDepthsBounds");
		}
	}

	public override void LoadWorldData(TagCompound tag)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		LoadPossiblyOldWorldData(tag);
		GraveyardBounds = tag.Get<Rectangle>("GraveyardBounds");
		NewBeginningsGraveRobberSpawnPos = tag.Get<Vector2>("NewBeginningsGraveRobberSpawnPos");
	}

	public override void NetReceive(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		bool num = ((BitsByte)(ref flags))[0];
		bool hasChamber = ((BitsByte)(ref flags))[1];
		bool hasDepths = ((BitsByte)(ref flags))[2];
		bool hasGraveyard = ((BitsByte)(ref flags))[3];
		bool hasGraveRobberSpawn = ((BitsByte)(ref flags))[4];
		if (num)
		{
			AltarPosition = Utils.ReadVector2(reader);
		}
		if (hasChamber)
		{
			Vector2 position = Utils.ReadVector2(reader);
			Vector2 size = Utils.ReadVector2(reader);
			BloodChamberBounds = new Rectangle((int)position.X, (int)position.Y, (int)size.X, (int)size.Y);
		}
		if (hasDepths)
		{
			Vector2 position2 = Utils.ReadVector2(reader);
			Vector2 size2 = Utils.ReadVector2(reader);
			AquaticDepthsBounds = new Rectangle((int)position2.X, (int)position2.Y, (int)size2.X, (int)size2.Y);
		}
		if (hasGraveyard)
		{
			Vector2 position3 = Utils.ReadVector2(reader);
			Vector2 size3 = Utils.ReadVector2(reader);
			GraveyardBounds = new Rectangle((int)position3.X, (int)position3.Y, (int)size3.X, (int)size3.Y);
		}
		if (hasGraveRobberSpawn)
		{
			NewBeginningsGraveRobberSpawnPos = Utils.ReadVector2(reader);
		}
	}

	public override void NetSend(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		bool hasAltar = HasAltar;
		bool hasChamber = BloodChamberBounds != BoundsDefault;
		bool hasDepths = AquaticDepthsBounds != BoundsDefault;
		bool hasGraveyard = GraveyardBounds != BoundsDefault;
		bool hasGraveRobberSpawn = HasGraveRobberSpawn;
		((BitsByte)(ref flags))[0] = hasAltar;
		((BitsByte)(ref flags))[1] = hasChamber;
		((BitsByte)(ref flags))[2] = hasDepths;
		((BitsByte)(ref flags))[3] = hasGraveyard;
		((BitsByte)(ref flags))[4] = hasGraveRobberSpawn;
		writer.Write(BitsByte.op_Implicit(flags));
		if (hasAltar)
		{
			Utils.WriteVector2(writer, AltarPosition);
		}
		if (hasChamber)
		{
			Utils.WriteVector2(writer, Utils.TopLeft(BloodChamberBounds));
			Utils.WriteVector2(writer, Utils.Size(BloodChamberBounds));
		}
		if (hasDepths)
		{
			Utils.WriteVector2(writer, Utils.TopLeft(AquaticDepthsBounds));
			Utils.WriteVector2(writer, Utils.Size(AquaticDepthsBounds));
		}
		if (hasGraveyard)
		{
			Utils.WriteVector2(writer, Utils.TopLeft(GraveyardBounds));
			Utils.WriteVector2(writer, Utils.Size(GraveyardBounds));
		}
		if (hasGraveRobberSpawn)
		{
			Utils.WriteVector2(writer, NewBeginningsGraveRobberSpawnPos);
		}
	}

	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected O, but got Unknown
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected O, but got Unknown
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Expected O, but got Unknown
		int genIndex = tasks.FindLastIndex((GenPass genpass) => genpass.Name.Equals("Shinies"));
		int indexToInsert = genIndex + 1;
		if (genIndex != -1)
		{
			int index = indexToInsert;
			string text = ((ModType)this).Mod.DisplayName + ": Shinies";
			object obj = _003C_003EO._003C1_003E__ThoriumOres;
			if (obj == null)
			{
				WorldGenLegacyMethod val = ThoriumOres;
				_003C_003EO._003C1_003E__ThoriumOres = val;
				obj = (object)val;
			}
			tasks.Insert(index, (GenPass)new PassLegacy(text, (WorldGenLegacyMethod)obj));
		}
		genIndex = tasks.FindLastIndex((GenPass genpass) => genpass.Name.Equals("Gems"));
		indexToInsert = genIndex + 1;
		if (genIndex != -1)
		{
			int index2 = indexToInsert;
			string text2 = ((ModType)this).Mod.DisplayName + ": Gem Ores";
			object obj2 = _003C_003EO._003C2_003E__GenerateGemOres;
			if (obj2 == null)
			{
				WorldGenLegacyMethod val2 = GenerateGemOres;
				_003C_003EO._003C2_003E__GenerateGemOres = val2;
				obj2 = (object)val2;
			}
			tasks.Insert(index2, (GenPass)new PassLegacy(text2, (WorldGenLegacyMethod)obj2));
		}
		genIndex = tasks.FindIndex((GenPass genpass) => genpass.Name.Equals("Gem Caves"));
		if (genIndex != -1)
		{
			tasks[genIndex] = (GenPass)(object)new GemCavesPass(((ModType)this).Mod);
		}
		genIndex = tasks.FindLastIndex((GenPass genpass) => genpass.Name.Equals("Random Gems"));
		indexToInsert = genIndex + 1;
		if (genIndex != -1)
		{
			int index3 = indexToInsert;
			string text3 = ((ModType)this).Mod.DisplayName + ": Random Gems";
			object obj3 = _003C_003EO._003C3_003E__RandomGems;
			if (obj3 == null)
			{
				WorldGenLegacyMethod val3 = RandomGems;
				_003C_003EO._003C3_003E__RandomGems = val3;
				obj3 = (object)val3;
			}
			tasks.Insert(index3, (GenPass)new PassLegacy(text3, (WorldGenLegacyMethod)obj3));
		}
		genIndex = tasks.FindLastIndex((GenPass genpass) => genpass.Name.Equals("Temple"));
		indexToInsert = genIndex + 1;
		if (genIndex != -1)
		{
			int index4 = indexToInsert;
			string text4 = ((ModType)this).Mod.DisplayName + ": Temple Statues";
			object obj4 = _003C_003EO._003C4_003E__AddTempleStatue;
			if (obj4 == null)
			{
				WorldGenLegacyMethod val4 = AddTempleStatue;
				_003C_003EO._003C4_003E__AddTempleStatue = val4;
				obj4 = (object)val4;
			}
			tasks.Insert(index4, (GenPass)new PassLegacy(text4, (WorldGenLegacyMethod)obj4));
		}
		genIndex = tasks.FindLastIndex((GenPass genpass) => genpass.Name.Equals("Piles"));
		indexToInsert = genIndex + 1;
		if (genIndex != -1)
		{
			int index5 = indexToInsert;
			string text5 = ((ModType)this).Mod.DisplayName + ": Gem Piles";
			object obj5 = _003C_003EO._003C5_003E__GemPiles;
			if (obj5 == null)
			{
				WorldGenLegacyMethod val5 = GemPiles;
				_003C_003EO._003C5_003E__GemPiles = val5;
				obj5 = (object)val5;
			}
			tasks.Insert(index5, (GenPass)new PassLegacy(text5, (WorldGenLegacyMethod)obj5));
		}
		genIndex = tasks.FindIndex((GenPass genpass) => genpass.Name.Equals("Piles"));
		indexToInsert = genIndex;
		if (genIndex != -1)
		{
			tasks.Insert(indexToInsert, (GenPass)(object)new GraveyardPass(((ModType)this).Mod));
		}
		genIndex = tasks.FindLastIndex((GenPass genpass) => genpass.Name.Equals("Planting Trees"));
		indexToInsert = genIndex + 1;
		if (genIndex != -1)
		{
			tasks.Insert(indexToInsert, (GenPass)(object)new GraveyardCleanupPass(((ModType)this).Mod));
		}
		genIndex = tasks.FindLastIndex((GenPass genpass) => genpass.Name.Equals("Dungeon"));
		indexToInsert = genIndex + 1;
		if (genIndex != -1)
		{
			int index6 = indexToInsert;
			string text6 = ((ModType)this).Mod.DisplayName + ": Biome Chests";
			object obj6 = _003C_003EO._003C6_003E__GenerateBiomeChests;
			if (obj6 == null)
			{
				WorldGenLegacyMethod val6 = GenerateBiomeChests;
				_003C_003EO._003C6_003E__GenerateBiomeChests = val6;
				obj6 = (object)val6;
			}
			tasks.Insert(index6, (GenPass)new PassLegacy(text6, (WorldGenLegacyMethod)obj6));
		}
		genIndex = tasks.FindIndex((GenPass genpass) => genpass.Name.Equals("Micro Biomes"));
		indexToInsert = genIndex;
		if (genIndex != -1)
		{
			tasks.Insert(++indexToInsert, (GenPass)(object)new PickaxeShrinePass(((ModType)this).Mod));
			tasks.Insert(++indexToInsert, (GenPass)(object)new AquaticDepthsBiomePass(((ModType)this).Mod));
			tasks.Insert(++indexToInsert, (GenPass)(object)new BloodChamberPass(((ModType)this).Mod));
			tasks.Insert(++indexToInsert, (GenPass)(object)new ScarletChestPlatformPass(((ModType)this).Mod));
			int index7 = ++indexToInsert;
			string text7 = ((ModType)this).Mod.DisplayName + ": Extra Loot";
			object obj7 = _003C_003EO._003C7_003E__GenerateExtraLoot;
			if (obj7 == null)
			{
				WorldGenLegacyMethod val7 = GenerateExtraLoot;
				_003C_003EO._003C7_003E__GenerateExtraLoot = val7;
				obj7 = (object)val7;
			}
			tasks.Insert(index7, (GenPass)new PassLegacy(text7, (WorldGenLegacyMethod)obj7));
		}
	}

	private static void AddTempleStatue(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = ((Mod)ThoriumMod.mod).DisplayName + ": " + ((object)PlacingTempleStatuesText).ToString();
		List<List<Point16>> statueLists = new List<List<Point16>>
		{
			new List<Point16>(),
			new List<Point16>(),
			new List<Point16>()
		};
		for (int i = GenVars.tLeft; i < GenVars.tRight; i++)
		{
			for (int j = GenVars.tTop; j < GenVars.tBottom; j++)
			{
				Tile tile = Framing.GetTileSafely(i, j);
				if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == 105 && ((Tile)(ref tile)).TileFrameY == 0)
				{
					int style = ((Tile)(ref tile)).TileFrameX / 36;
					if (((Tile)(ref tile)).TileFrameX % 36 == 0 && style >= 43 && style <= 45)
					{
						statueLists[style - 43].Add(new Point16(i, j));
					}
				}
			}
		}
		List<Point16> allStatues = new List<Point16>();
		for (int k = 0; k < statueLists.Count; k++)
		{
			if (statueLists[k].Count > 0)
			{
				statueLists[k].RemoveAt(WorldGen.genRand.Next(statueLists[k].Count));
				if (statueLists[k].Count > 0)
				{
					allStatues.AddRange(statueLists[k]);
				}
			}
		}
		int chance = 1;
		ushort statueType = (ushort)ModContent.TileType<Statues>();
		for (int i2 = allStatues.Count - 1; i2 >= 0; i2--)
		{
			if (Utils.NextBool(WorldGen.genRand, chance))
			{
				chance += 2;
				int index = WorldGen.genRand.Next(allStatues.Count);
				Point16 point16 = allStatues[index];
				for (int l = 0; l < 2; l++)
				{
					for (int m = 0; m < 3; m++)
					{
						Tile tile2 = Framing.GetTileSafely(l + point16.X, m + point16.Y);
						((Tile)(ref tile2)).TileType = statueType;
						((Tile)(ref tile2)).TileFrameX = (short)(18 * l);
						((Tile)(ref tile2)).TileFrameY = (short)(108 + 18 * m);
					}
				}
				allStatues.RemoveAt(index);
			}
		}
	}

	private static void GenerateGemOres(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = Language.GetTextValue("LegacyWorldGen.23");
		for (int i = 0; i < 2; i++)
		{
			int type = ((i == 0) ? ModContent.TileType<global::ThoriumMod.Tiles.Opal>() : ModContent.TileType<global::ThoriumMod.Tiles.Aquamarine>());
			int amount = (int)((float)Main.maxTilesX * ((i == 0) ? 0.4f : 0.35f) * 0.2f);
			for (int k = 0; k < amount; k++)
			{
				int minY = (int)Main.worldSurface;
				int maxY = Main.maxTilesY;
				if (WorldGen.remixWorldGen)
				{
					maxY = Main.maxTilesY - 360;
				}
				int minX = 0;
				int maxX = Main.maxTilesX;
				if (RemnantsEnabled && maxX - 2 * RemnantsNoOreInMapEdgesZone > minX)
				{
					minX += RemnantsNoOreInMapEdgesZone;
					maxX -= RemnantsNoOreInMapEdgesZone;
				}
				int x = WorldGen.genRand.Next(minX, maxX);
				int y = WorldGen.genRand.Next(minY, maxY);
				while (true)
				{
					Tile val = ((Tilemap)(ref Main.tile))[x, y];
					if (((Tile)(ref val)).TileType == 1)
					{
						break;
					}
					x = WorldGen.genRand.Next(minX, maxX);
					y = WorldGen.genRand.Next(minY, maxY);
				}
				WorldGen.TileRunner(x, y, (double)WorldGen.genRand.Next(2, 6), WorldGen.genRand.Next(3, 7), type, false, 0.0, 0.0, false, true, -1);
			}
		}
	}

	private static void GenerateExtraLoot(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		progress.Message = ((Mod)ThoriumMod.mod).DisplayName + ": " + ((object)GeneratingExtraLootText).ToString();
		HashSet<ChestStyle> chestStyles = new HashSet<ChestStyle>
		{
			ChestStyle.Wooden,
			ChestStyle.Gold,
			ChestStyle.LockedGold,
			ChestStyle.RichMahogany,
			ChestStyle.Ivy,
			ChestStyle.LivingWood,
			ChestStyle.WebCovered,
			ChestStyle.Water,
			ChestStyle.Mushroom,
			ChestStyle.Granite,
			ChestStyle.Marble,
			ChestStyle.Lihzahrd,
			ChestStyle.LockedShadow,
			ChestStyle.Sandstone,
			ChestStyle.Ice,
			ChestStyle.DesertDungeon
		};
		Dictionary<ChestStyle, List<Chest>> chestLists = new Dictionary<ChestStyle, List<Chest>>();
		for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
		{
			Chest chest = Main.chest[chestIndex];
			if (chest == null || !WorldGen.InWorld(chest.x, chest.y, 42))
			{
				continue;
			}
			Tile tile = ((Tilemap)(ref Main.tile))[chest.x, chest.y];
			if (chest.item == null || (((Tile)(ref tile)).TileType != 21 && ((Tile)(ref tile)).TileType != 467))
			{
				continue;
			}
			int chestStyleOffset = 0;
			if (((Tile)(ref tile)).TileType == 467)
			{
				chestStyleOffset = 54;
			}
			ChestStyle style = (ChestStyle)(((Tile)(ref tile)).TileFrameX / 36 + chestStyleOffset);
			if (chestStyles.Contains(style) && (style != ChestStyle.LockedGold || Main.wallDungeon[((Tile)(ref tile)).WallType]) && (style != ChestStyle.Wooden || !Main.wallDungeon[((Tile)(ref tile)).WallType]))
			{
				if (style == ChestStyle.Mushroom || style == ChestStyle.Granite || style == ChestStyle.Marble)
				{
					style = ChestStyle.Gold;
				}
				if (!chestLists.ContainsKey(style))
				{
					chestLists[style] = new List<Chest>();
					ChestsWithNewItems[style] = new HashSet<Chest>();
				}
				chestLists[style].Add(chest);
			}
		}
		if (chestLists.ContainsKey(ChestStyle.Wooden))
		{
			ReplaceRareItemsInChests(chestLists[ChestStyle.Wooden], new int[2]
			{
				ModContent.ItemType<Flute>(),
				ModContent.ItemType<RecoveryWand>()
			});
		}
		if (chestLists.ContainsKey(ChestStyle.WebCovered))
		{
			ReplaceRareItemsInChests(chestLists[ChestStyle.WebCovered], new int[1] { ModContent.ItemType<Webgun>() });
		}
		if (chestLists.ContainsKey(ChestStyle.Sandstone))
		{
			ReplaceRareItemsInChests(chestLists[ChestStyle.Sandstone], new int[1] { ModContent.ItemType<LightningClaves>() });
		}
		if (chestLists.ContainsKey(ChestStyle.Gold))
		{
			ReplaceRareItemsInChests(chestLists[ChestStyle.Gold], new int[2]
			{
				ModContent.ItemType<EnchantedStaff>(),
				ModContent.ItemType<EnchantedCane>()
			});
			ReplaceItemInChests(chestLists[ChestStyle.Gold], new Dictionary<int, float>
			{
				{ 42, 0.33f },
				{ 279, 0.66f }
			}, ModContent.ItemType<EnchantedKnife>(), 75, 125);
		}
		if (chestLists.ContainsKey(ChestStyle.LivingWood))
		{
			ReplaceRareItemsInChests(chestLists[ChestStyle.LivingWood], new int[2]
			{
				ModContent.ItemType<LivingWoodSap>(),
				ModContent.ItemType<SeedofHope>()
			});
		}
		if (chestLists.ContainsKey(ChestStyle.Ivy))
		{
			List<int> rareItemList = new List<int> { ModContent.ItemType<ForestOcarina>() };
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleTheDigester)
			{
				rareItemList.Add(ModContent.ItemType<TheDigester>());
			}
			ReplaceRareItemsInChests(chestLists[ChestStyle.Ivy], rareItemList.ToArray());
			ReplaceItemInChests(chestLists[ChestStyle.Ivy], new int[2] { 42, 279 }, ModContent.ItemType<Bolas>(), 0.5f, 50, 75);
		}
		if (chestLists.ContainsKey(ChestStyle.Ice) && ThoriumConfigServer.Instance.donatorOther.toggleFrozenTiara)
		{
			ReplaceItemInChests(chestLists[ChestStyle.Ice], 669, ModContent.ItemType<FrozenTiara>(), 0.5f);
		}
		if (chestLists.ContainsKey(ChestStyle.RichMahogany))
		{
			ReplaceItemInChests(chestLists[ChestStyle.RichMahogany], new Dictionary<int, float>
			{
				{ 42, 0.5f },
				{ 279, 0.75f }
			}, ModContent.ItemType<Bolas>(), 50, 75);
		}
		if (chestLists.ContainsKey(ChestStyle.Lihzahrd))
		{
			ReplaceItemInChests(chestLists[ChestStyle.Lihzahrd], new int[3] { 41, 42, 279 }, ModContent.ItemType<LihzahrdKukri>(), 1f, 50, 100);
		}
		if (chestLists.ContainsKey(ChestStyle.Water))
		{
			ReplaceRareItemsInChests(chestLists[ChestStyle.Water], new int[1] { ModContent.ItemType<BubbleMagnet>() });
		}
		if (chestLists.ContainsKey(ChestStyle.LockedGold))
		{
			ReplaceRareItemsInChests(chestLists[ChestStyle.LockedGold], new int[5]
			{
				ModContent.ItemType<NaiadShiv>(),
				ModContent.ItemType<BoneReaper>(),
				ModContent.ItemType<StreamSting>(),
				ModContent.ItemType<HighTide>(),
				ModContent.ItemType<StrongestLink>()
			}, GenerateDungeonChest);
			ReplaceItemInChests(chestLists[ChestStyle.LockedGold], 188, ModContent.ItemType<MidnightOil>(), 0.5f);
		}
		if (chestLists.ContainsKey(ChestStyle.LockedShadow))
		{
			List<int> rareItemList2 = new List<int>
			{
				ModContent.ItemType<EternalNight>(),
				ModContent.ItemType<Nocturne>(),
				ModContent.ItemType<LightsLament>()
			};
			if (ThoriumConfigServer.Instance.donatorAccessories.toggleIncandescentSpark)
			{
				rareItemList2.Add(ModContent.ItemType<IncandescentAlacrity>());
			}
			ReplaceRareItemsInChests(chestLists[ChestStyle.LockedShadow], rareItemList2.ToArray(), GenerateShadowChest);
		}
		if (!ChestDebugging)
		{
			return;
		}
		ChestLogging("####### RARE ITEM REPORT (some chest entries will be empty since not all chest types are populated)");
		foreach (KeyValuePair<ChestStyle, HashSet<Chest>> pair in ChestsWithNewItems)
		{
			int total = chestLists[pair.Key].Count;
			int news = pair.Value.Count;
			ChestLogging($"{pair.Key}: {news}/{total}");
		}
	}

	private static void ThoriumOres(GenerationProgress progress, GameConfiguration configuration)
	{
		progress.Message = ((Mod)ThoriumMod.mod).DisplayName + ": " + Language.GetTextValue("LegacyWorldGen.16");
		int worldSize = Main.maxTilesX * Main.maxTilesY;
		int type = ModContent.TileType<global::ThoriumMod.Tiles.ThoriumOre>();
		int minY = (int)((float)Main.maxTilesY * 0.5f);
		int maxY = Main.maxTilesY;
		if (RemnantsEnabled && maxY - RemnantsNoOreInHellZone > minY)
		{
			maxY -= RemnantsNoOreInHellZone;
		}
		int minX = 0;
		int maxX = Main.maxTilesX;
		if (RemnantsEnabled && maxX - 2 * RemnantsNoOreInMapEdgesZone > minX)
		{
			minX += RemnantsNoOreInMapEdgesZone;
			maxX -= RemnantsNoOreInMapEdgesZone;
		}
		if (WorldGen.remixWorldGen)
		{
			minY = (int)Main.worldSurface;
			maxY = (int)((float)Main.maxTilesY * 0.5f) + 120;
		}
		for (int k = 0; (double)k < (double)worldSize * 0.00015; k++)
		{
			WorldGen.TileRunner(WorldGen.genRand.Next(minX, maxX), WorldGen.genRand.Next(minY, maxY), (double)WorldGen.genRand.Next(4, 8), WorldGen.genRand.Next(4, 8), type, false, 0.0, 0.0, false, true, -1);
		}
		type = ModContent.TileType<SmoothCoal>();
		minY = (int)GenVars.rockLayerHigh;
		maxY = Main.maxTilesY;
		if (RemnantsEnabled && maxY - RemnantsNoOreInHellZone > minY)
		{
			maxY -= RemnantsNoOreInHellZone;
		}
		if (WorldGen.remixWorldGen)
		{
			minY = (int)Main.worldSurface;
			maxY = (int)GenVars.rockLayerLow;
		}
		for (int i = 0; (double)i < (double)worldSize * 0.00012; i++)
		{
			WorldGen.TileRunner(WorldGen.genRand.Next(minX, maxX), WorldGen.genRand.Next(minY, maxY), (double)WorldGen.genRand.Next(3, 6), WorldGen.genRand.Next(3, 6), type, false, 0.0, 0.0, false, true, -1);
		}
		type = ModContent.TileType<global::ThoriumMod.Tiles.LifeQuartz>();
		minY = (int)GenVars.rockLayerHigh;
		maxY = Main.maxTilesY;
		if (RemnantsEnabled && maxY - RemnantsNoOreInHellZone > minY)
		{
			maxY -= RemnantsNoOreInHellZone;
		}
		if (WorldGen.remixWorldGen)
		{
			minY = (int)Main.worldSurface;
			maxY = (int)GenVars.rockLayerLow;
		}
		for (int j = 0; (double)j < (double)worldSize * 0.0001; j++)
		{
			WorldGen.TileRunner(WorldGen.genRand.Next(minX, maxX), WorldGen.genRand.Next(minY, maxY), (double)WorldGen.genRand.Next(3, 6), WorldGen.genRand.Next(3, 6), type, false, 0.0, 0.0, false, true, -1);
		}
	}

	private static void GenerateBiomeChests(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		int MinX = GenVars.dMinX + 25;
		int MaxX = GenVars.dMaxX - 25;
		if (MinX >= MaxX)
		{
			MinX = MaxX - 10;
		}
		int MinY = Math.Max(GenVars.dungeonY, (int)Main.worldSurface);
		int MaxY = GenVars.dMaxY - 25;
		if (MinY >= MaxY)
		{
			MinY = MaxY - 10;
		}
		int[] ChestTypes = new int[2]
		{
			ModContent.TileType<global::ThoriumMod.Tiles.AquaticDepthsBiomeChest>(),
			ModContent.TileType<UnderworldChest>()
		};
		int[] ItemTypes = new int[2]
		{
			ModContent.ItemType<Fishbone>(),
			ModContent.ItemType<PhoenixStaff>()
		};
		progress.Message = ((Mod)ThoriumMod.mod).DisplayName + ": " + ((object)BiomeChestsText).ToString();
		int rounds = 1;
		for (int i = 0; i < ChestTypes.Length * rounds; i++)
		{
			Chest chest = null;
			int attempts = 0;
			while (chest == null && attempts < 1000)
			{
				attempts++;
				int x = WorldGen.genRand.Next(MinX, MaxX);
				int y = WorldGen.genRand.Next(MinY, MaxY);
				Tile tile = ((Tilemap)(ref Main.tile))[x, y];
				if (Main.wallDungeon[((Tile)(ref tile)).WallType] && !((Tile)(ref tile)).HasTile)
				{
					chest = AddChestWithDefaultLoot(x, y, (ushort)ChestTypes[i % ChestTypes.Length], 1u, 2);
				}
			}
			if (chest != null)
			{
				chest.item[0].SetDefaults(ItemTypes[i % ChestTypes.Length]);
				chest.item[0].Prefix(-1);
			}
		}
	}

	private static List<Chest> GenerateDungeonChest(int amount)
	{
		List<Chest> chests = new List<Chest>();
		List<int> rooms = new List<int>(Enumerable.Range(0, GenVars.numDRooms));
		while (rooms.Count > 0 && amount > 0)
		{
			int rRoom = WorldGen.genRand.Next(rooms.Count);
			int cRoom = rooms[rRoom];
			rooms.RemoveAt(rRoom);
			int attempts = 0;
			while (attempts < 1000)
			{
				int range = (int)((float)GenVars.dRoomSize[cRoom] * 0.4f);
				int y = GenVars.dRoomY[cRoom] + WorldGen.genRand.Next(-range, range + 1);
				if ((double)y < Main.worldSurface + 50.0)
				{
					attempts += 100;
					continue;
				}
				Chest chest = AddChestWithDefaultLoot(GenVars.dRoomX[cRoom] + WorldGen.genRand.Next(-range, range + 1), y, 21, 1u, 2);
				if (chest != null)
				{
					chests.Add(chest);
					amount--;
					break;
				}
				attempts++;
			}
		}
		return chests;
	}

	private static List<Chest> GenerateShadowChest(int amount)
	{
		List<Chest> chests = new List<Chest>();
		for (int attempts = 0; attempts < 1000; attempts++)
		{
			if (amount <= 0)
			{
				break;
			}
			int i = WorldGen.genRand.Next(20, Main.maxTilesX - 20);
			int y = WorldGen.genRand.Next(Main.maxTilesY - 200, Main.maxTilesY - 50);
			Chest chest = AddChestWithDefaultLoot(i, y, 21, 1u, 4, notNearOtherChests: true);
			if (chest != null)
			{
				chests.Add(chest);
				amount--;
				break;
			}
		}
		return chests;
	}

	private static void RandomGems(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int gemAmount = (int)((float)Main.maxTilesX * 0.12f);
		int placedGem = ModContent.TileType<PlacedGem>();
		for (int k = 0; k < gemAmount; k++)
		{
			int x = WorldGen.genRand.Next(20, Main.maxTilesX - 20);
			int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 300);
			Tile tile = Framing.GetTileSafely(x, y);
			if (!((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).LiquidType != 1 && !Main.wallDungeon[((Tile)(ref tile)).WallType] && ((Tile)(ref tile)).WallType != 27 && TileLoader.CanPlace(x, y, placedGem))
			{
				WorldGen.PlaceTile(x, y, placedGem, true, false, -1, 0);
				((Tile)(ref tile)).TileFrameX = (short)(WorldGen.genRand.Next(2) * 18);
			}
		}
	}

	private static void GemPiles(GenerationProgress progress, GameConfiguration configuration)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		HashSet<ushort> badTiles = new HashSet<ushort> { 30, 19, 25, 203, 162, 147, 161, 151, 274 };
		int gemPilesGenerated = 0;
		for (int i = 25; i < Main.maxTilesX - 25; i++)
		{
			for (int j = (int)Main.worldSurface; j < Main.maxTilesY - 300; j++)
			{
				Tile tile = Framing.GetTileSafely(i, j);
				if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == 185 && ((Tile)(ref tile)).TileFrameY / 18 == 1 && ((Tile)(ref tile)).TileFrameX % 36 == 0 && ((Tile)(ref tile)).TileFrameX / 36 >= 19 && ((Tile)(ref tile)).TileFrameX % 36 <= 24)
				{
					gemPilesGenerated++;
				}
			}
		}
		gemPilesGenerated /= 6;
		gemPilesGenerated += (int)Utils.NextFloat(WorldGen.genRand, (float)gemPilesGenerated * -0.2f, (float)gemPilesGenerated * 0.6f);
		if (gemPilesGenerated < 10)
		{
			gemPilesGenerated = 10;
		}
		Main.tileSolid[190] = false;
		Main.tileSolid[192] = false;
		Main.tileSolid[196] = false;
		Main.tileSolid[189] = false;
		Main.tileSolid[202] = false;
		Main.tileSolid[225] = false;
		for (int k = 0; k < gemPilesGenerated; k++)
		{
			bool generated = false;
			while (!generated)
			{
				int gemX = WorldGen.genRand.Next(45, Main.maxTilesX - 45);
				int gemY = WorldGen.genRand.Next((int)Main.worldSurface, Main.maxTilesY - 300);
				Tile val = ((Tilemap)(ref Main.tile))[gemX, gemY];
				if (((Tile)(ref val)).HasTile)
				{
					continue;
				}
				bool[] wallDungeon = Main.wallDungeon;
				val = ((Tilemap)(ref Main.tile))[gemX, gemY];
				if (wallDungeon[((Tile)(ref val)).WallType])
				{
					continue;
				}
				val = ((Tilemap)(ref Main.tile))[gemX, gemY];
				if (((Tile)(ref val)).WallType == 87)
				{
					continue;
				}
				while (true)
				{
					val = ((Tilemap)(ref Main.tile))[gemX, gemY + 1];
					if (((Tile)(ref val)).HasTile || gemY >= Main.maxTilesY - 300)
					{
						break;
					}
					gemY++;
				}
				if (gemY >= Main.maxTilesY - 300)
				{
					continue;
				}
				bool[] wallDungeon2 = Main.wallDungeon;
				val = ((Tilemap)(ref Main.tile))[gemX, gemY];
				if (wallDungeon2[((Tile)(ref val)).WallType])
				{
					continue;
				}
				val = ((Tilemap)(ref Main.tile))[gemX, gemY];
				if (((Tile)(ref val)).WallType != 87)
				{
					val = ((Tilemap)(ref Main.tile))[gemX, gemY + 1];
					if (!badTiles.Contains(((Tile)(ref val)).TileType))
					{
						WorldGen.PlaceObject(gemX, gemY, ModContent.TileType<GemPile>(), true, WorldGen.genRand.Next(2), 0, -1, -1);
						val = ((Tilemap)(ref Main.tile))[gemX, gemY];
						generated = ((Tile)(ref val)).TileType == (ushort)ModContent.TileType<GemPile>();
					}
				}
			}
		}
		Main.tileSolid[190] = true;
		Main.tileSolid[192] = true;
		Main.tileSolid[196] = true;
		Main.tileSolid[189] = true;
		Main.tileSolid[202] = true;
		Main.tileSolid[225] = true;
	}

	private static void ChestLogging(string message)
	{
		if (ChestDebugging)
		{
			((Mod)ThoriumMod.mod).Logger.Info((object)message);
		}
	}

	public static void ReplaceItemInChests(IList<Chest> chestList, int[] itemsToReplace, int newItem, float chance, int min = 1, int max = 1)
	{
		Dictionary<int, float> dict = new Dictionary<int, float>();
		for (int i = 0; i < itemsToReplace.Length; i++)
		{
			dict.Add(itemsToReplace[i], chance);
		}
		ReplaceItemInChests(chestList, dict, newItem, min, max);
	}

	public static void ReplaceItemInChests(IList<Chest> chestList, int itemToReplace, int newItem, float chance, int min = 1, int max = 1)
	{
		Dictionary<int, float> dict = new Dictionary<int, float> { { itemToReplace, chance } };
		ReplaceItemInChests(chestList, dict, newItem, min, max);
	}

	public static void ReplaceItemInChests(IList<Chest> chestList, Dictionary<int, float> itemsToReplaceWithChance, int newItem, int min = 1, int max = 1)
	{
		for (int i = 0; i < chestList.Count; i++)
		{
			Chest chest = chestList[i];
			for (int k = 0; k < chest.item.Length; k++)
			{
				Item item = chest.item[k];
				if (item != null && !item.IsAir && itemsToReplaceWithChance.TryGetValue(item.type, out var chance) && !(Utils.NextFloat(WorldGen.genRand) > chance))
				{
					int stack = item.stack;
					int maxExclusive = max + 1;
					if (min > 0 && maxExclusive > min)
					{
						stack = ((max > min) ? WorldGen.genRand.Next(min, maxExclusive) : min);
					}
					item.SetDefaults(newItem);
					item.stack = stack;
				}
			}
		}
	}

	public static void ReplaceRareItemsInChests(IList<Chest> chestList, IList<int> itemsToPlaceInChests, Func<int, IList<Chest>> generateChestFunc = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		Tile val = ((Tilemap)(ref Main.tile))[chestList[0].x, chestList[0].y];
		ChestStyle style = (ChestStyle)(((Tile)(ref val)).TileFrameX / 36);
		string methodCall = $"{"ReplaceRareItemsInChests"} for {style}";
		ChestLogging(methodCall + " #######");
		ChestLogging(methodCall + ", placing items: " + string.Join(", ", ((IEnumerable<int>)itemsToPlaceInChests).Select((Func<int, string>)Lang.GetItemNameValue)));
		List<Chest> availableChests = new List<Chest>(chestList);
		int itemCount = itemsToPlaceInChests.Count;
		int itemChoice = 0;
		int slot = 0;
		int itemsInChestsCount = availableChests.Count;
		if (availableChests.Count < itemCount)
		{
			int neededChests = itemCount - availableChests.Count;
			if (generateChestFunc != null)
			{
				IList<Chest> chests = generateChestFunc(neededChests);
				availableChests.AddRange(chests);
				for (int i = 0; i < chests.Count; i++)
				{
					chestList.Add(chests[i]);
				}
			}
		}
		while (availableChests.Count > 0)
		{
			int index = WorldGen.genRand.Next(availableChests.Count);
			Chest chest = availableChests[index];
			float extraItemCountFillPercent = 0.25f;
			int extraItemCount = Math.Max(0, itemsInChestsCount - itemCount);
			extraItemCount = (int)((float)extraItemCount * extraItemCountFillPercent);
			if (itemChoice < itemCount || itemChoice - itemCount < extraItemCount)
			{
				if (!chest.item[slot].IsAir)
				{
					int lastEmptySlot = -1;
					for (int i2 = chest.item.Length - 1; i2 >= slot + 1; i2--)
					{
						if (chest.item[i2].IsAir && !chest.item[i2 - 1].IsAir)
						{
							lastEmptySlot = i2;
							break;
						}
					}
					if (lastEmptySlot == -1)
					{
						lastEmptySlot = WorldGen.genRand.Next(1, chest.item.Length - 1);
					}
					for (int i3 = lastEmptySlot; i3 >= slot + 1; i3--)
					{
						chest.item[i3] = chest.item[i3 - 1];
					}
					ChestLogging(methodCall + ", item in slot before shifting: " + Lang.GetItemNameValue(chest.item[slot].type));
				}
				else
				{
					ChestLogging(methodCall + ", slot empty");
				}
				chest.item[slot] = new Item();
				chest.item[slot].SetDefaults((itemChoice < itemCount) ? itemsToPlaceInChests[itemChoice] : Utils.Next<int>(WorldGen.genRand, itemsToPlaceInChests));
				chest.item[slot].Prefix(-1);
				ChestLogging(methodCall + ", placing item: " + Lang.GetItemNameValue(chest.item[slot].type));
				ChestsWithNewItems[style].Add(chest);
				itemChoice++;
			}
			availableChests.RemoveAt(index);
		}
	}

	public static Chest AddChestWithDefaultLoot(int i, int j, ushort type = 21, uint emptySlots = 1u, int Style = 0, bool notNearOtherChests = false)
	{
		Chest chest = null;
		while (j < Main.maxTilesY - 210)
		{
			if (!WorldGen.SolidTile(i, j, false))
			{
				j++;
				continue;
			}
			int chestIndex = WorldGen.PlaceChest(i - 1, j - 1, type, notNearOtherChests, Style);
			if (chestIndex < 0)
			{
				break;
			}
			chest = Main.chest[chestIndex];
			uint itemIndex = emptySlots;
			while (itemIndex == emptySlots)
			{
				_ = ThoriumMod.mod;
				bool AquaticChest = type == ModContent.TileType<global::ThoriumMod.Tiles.AquaticDepthsBiomeChest>();
				bool UnderworldChest = type == ModContent.TileType<UnderworldChest>();
				bool ScarletChest = type == ModContent.TileType<ScarletChest>();
				bool VanillaChest = type == 21;
				if (VanillaChest && (double)j < Main.rockLayer)
				{
					if (Utils.NextBool(WorldGen.genRand, 3))
					{
						chest.item[itemIndex++].SetDefaults(166, WorldGen.genRand.Next(10, 20));
					}
					if (Utils.NextBool(WorldGen.genRand, 5))
					{
						chest.item[itemIndex++].SetDefaults(52);
					}
					if (Utils.NextBool(WorldGen.genRand, 3))
					{
						chest.item[itemIndex++].SetDefaults(965, WorldGen.genRand.Next(50, 101));
					}
					if (Utils.NextBool(WorldGen.genRand))
					{
						chest.item[itemIndex++].SetDefaults(Utils.NextBool(WorldGen.genRand) ? GenVars.ironBar : GenVars.silverBar, WorldGen.genRand.Next(5, 15));
					}
					if (Utils.NextBool(WorldGen.genRand))
					{
						chest.item[itemIndex++].SetDefaults(Utils.NextBool(WorldGen.genRand) ? 40 : 42, WorldGen.genRand.Next(25, 50));
					}
					if (Utils.NextBool(WorldGen.genRand))
					{
						chest.item[itemIndex++].SetDefaults(28, WorldGen.genRand.Next(3, 6));
					}
					if (!Utils.NextBool(WorldGen.genRand, 3))
					{
						int[] items = new int[9] { 289, 298, 299, 290, 303, 291, 304, 2322, 2329 };
						chest.item[itemIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, items), WorldGen.genRand.Next(1, 3));
					}
					if (!Utils.NextBool(WorldGen.genRand, 3))
					{
						chest.item[itemIndex++].SetDefaults(2350, WorldGen.genRand.Next(1, 3));
					}
					if (Utils.NextBool(WorldGen.genRand))
					{
						chest.item[itemIndex++].SetDefaults(8, WorldGen.genRand.Next(10, 21));
					}
					if (Utils.NextBool(WorldGen.genRand))
					{
						chest.item[itemIndex++].SetDefaults(72, WorldGen.genRand.Next(50, 90));
					}
					continue;
				}
				bool HellChest = j > Main.maxTilesY - 205;
				if (((VanillaChest && !HellChest) || ScarletChest) && Utils.NextBool(WorldGen.genRand, 5))
				{
					int cItem = 43;
					chest.item[itemIndex++].SetDefaults(cItem);
				}
				if (Utils.NextBool(WorldGen.genRand, 3))
				{
					chest.item[itemIndex++].SetDefaults(167);
				}
				if (!ScarletChest && !HellChest && Utils.NextBool(WorldGen.genRand, 4))
				{
					chest.item[itemIndex++].SetDefaults(51, WorldGen.genRand.Next(25, 51));
				}
				if (Utils.NextBool(WorldGen.genRand))
				{
					int cItem = (Utils.NextBool(WorldGen.genRand) ? GenVars.goldBar : GenVars.silverBar);
					int addAmount = 0;
					if (AquaticChest)
					{
						cItem = ModContent.ItemType<AquaiteBar>();
						addAmount = 6;
					}
					else if (ScarletChest)
					{
						cItem = ModContent.ItemType<ThoriumBar>();
						addAmount = -2;
					}
					else if (UnderworldChest)
					{
						cItem = 175;
						addAmount = 6;
					}
					else if (HellChest)
					{
						cItem = (Utils.NextBool(WorldGen.genRand) ? GenVars.goldBar : 117);
						addAmount = 11;
					}
					chest.item[itemIndex++].SetDefaults(cItem, WorldGen.genRand.Next(3 + addAmount, 11 + addAmount * 2));
				}
				if (Utils.NextBool(WorldGen.genRand))
				{
					int cItem = (Utils.NextBool(WorldGen.genRand) ? 41 : ModContent.ItemType<EnchantedKnife>());
					int addAmount2 = 0;
					if (!VanillaChest)
					{
						addAmount2 += 40;
						if (AquaticChest)
						{
							cItem = ModContent.ItemType<CoralDart>();
						}
						else if (UnderworldChest)
						{
							cItem = 265;
						}
						if (ScarletChest && Utils.NextBool(WorldGen.genRand, 3))
						{
							cItem = 97;
						}
					}
					else if (HellChest)
					{
						cItem = (Utils.NextBool(WorldGen.genRand) ? 265 : 278);
						addAmount2 = 17;
					}
					chest.item[itemIndex++].SetDefaults(cItem, WorldGen.genRand.Next(25 + addAmount2, 51 + addAmount2 * 2));
				}
				if (!HellChest && Utils.NextBool(WorldGen.genRand))
				{
					chest.item[itemIndex++].SetDefaults(AquaticChest ? ModContent.ItemType<SpringWater>() : 188, WorldGen.genRand.Next(3, 6));
				}
				if (!Utils.NextBool(WorldGen.genRand, HellChest ? 4 : 3))
				{
					int[] items2 = new int[6] { 296, 295, 299, 302, 303, 305 };
					if (AquaticChest)
					{
						items2[1] = ModContent.ItemType<AquaPotion>();
						items2[4] = 291;
						items2[5] = 289;
					}
					else if (UnderworldChest)
					{
						items2[1] = 2345;
						items2[2] = 292;
						items2[3] = 2323;
					}
					else if (ScarletChest)
					{
						items2[1] = ModContent.ItemType<BloodPotion>();
						items2[3] = (WorldGen.crimson ? 2347 : 2349);
					}
					else if (HellChest)
					{
						items2 = new int[7] { 296, 295, 297, 288, 294, 293, 2323 };
					}
					chest.item[itemIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, items2), WorldGen.genRand.Next(1, 3));
				}
				if (Utils.NextBool(WorldGen.genRand, 3) ^ HellChest)
				{
					int[] items3 = new int[7] { 301, 302, 297, 304, 2351, 2329, 2329 };
					if (AquaticChest)
					{
						items3[1] = 2354;
						items3[5] = ModContent.ItemType<FrenzyPotion>();
						items3[6] = 2356;
					}
					else if (UnderworldChest || ScarletChest)
					{
						items3[1] = ModContent.ItemType<ConflagrationPotion>();
						items3[2] = 288;
						items3[5] = 2348;
					}
					else if (HellChest)
					{
						items3 = new int[8] { 301, 302, 305, 288, 300, 2351, 2345, 2348 };
					}
					chest.item[itemIndex++].SetDefaults(Utils.Next<int>(WorldGen.genRand, items3), WorldGen.genRand.Next(1, 3));
				}
				if (Utils.NextBool(WorldGen.genRand, HellChest ? 3 : 2))
				{
					int cItem = 2350;
					int addAmount3 = 0;
					if (ScarletChest)
					{
						cItem = (Utils.NextBool(WorldGen.genRand) ? 166 : ModContent.ItemType<EscapeRocket>());
						addAmount3 = 4;
					}
					else if (AquaticChest)
					{
						cItem = 3196;
						addAmount3 = 9;
					}
					chest.item[itemIndex++].SetDefaults(cItem, WorldGen.genRand.Next(1, 3) * addAmount3);
				}
				if (Utils.NextBool(WorldGen.genRand))
				{
					int cItem = (Utils.NextBool(WorldGen.genRand) ? 8 : 282);
					if (AquaticChest)
					{
						cItem = ((cItem == 8) ? 286 : cItem);
					}
					else if (UnderworldChest && Utils.NextBool(WorldGen.genRand))
					{
						cItem = 433;
					}
					else if (ScarletChest)
					{
						cItem = ((cItem == 282) ? 3002 : cItem);
					}
					chest.item[itemIndex++].SetDefaults(cItem, WorldGen.genRand.Next(15, 30));
				}
				if (Utils.NextBool(WorldGen.genRand))
				{
					int addAmount4 = (ScarletChest ? 3 : ((!HellChest) ? 1 : 2));
					chest.item[itemIndex++].SetDefaults(73, WorldGen.genRand.Next(1, 3) * addAmount4);
				}
			}
		}
		return chest;
	}

	/// <summary>
	/// inspired by Terraria's ShapeRunner in GameContent.Generation - added support for specific dither forms and stop strength
	/// </summary>
	public static void CustomTileRunner(UnifiedRandom rand, Point origin, float startStength, float stopStrength, int stepsCount, Vector2 startVelocity, Action<int, int> action, DitherType ditherForm = DitherType.None)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		float stepsRemaining = stepsCount;
		float totalSteps = stepsCount;
		double strength = startStength;
		Vector2 position = Utils.ToVector2(origin);
		Vector2 velocity = ((startVelocity == Vector2.Zero) ? Utils.RandomVector2(rand, -1f, 1f) : startVelocity);
		while (stepsRemaining > 0f && strength > 0.0)
		{
			strength = startStength * (stepsRemaining / totalSteps);
			if (strength < (double)stopStrength)
			{
				break;
			}
			stepsRemaining -= 1f;
			double halfStrength = strength * 0.5;
			int num = Math.Max(1, (int)((double)position.X - halfStrength));
			int minTileY = Math.Max(1, (int)((double)position.Y - halfStrength));
			int maxTileX = Math.Min(Main.maxTilesX, (int)((double)position.X + halfStrength));
			int maxTileY = Math.Min(Main.maxTilesY, (int)((double)position.Y + halfStrength));
			float randomFloat = Utils.NextFloat(WorldGen.genRand);
			for (int x = num; x < maxTileX; x++)
			{
				for (int y = minTileY; y < maxTileY; y++)
				{
					bool ditherSkip = false;
					if (ditherForm == DitherType.Diamond)
					{
						ditherSkip = (double)(Math.Abs((float)x - position.X) + Math.Abs((float)y - position.Y)) >= halfStrength;
					}
					if (ditherForm == DitherType.Circle)
					{
						ditherSkip = (double)Vector2.DistanceSquared(new Vector2((float)x, (float)y), position) >= halfStrength * halfStrength;
					}
					if (ditherForm == DitherType.HorizontalElipse)
					{
						Vector2 val = (new Vector2((float)x, (float)y) - position) * new Vector2(1f, 1.3f + randomFloat * 0.7f);
						ditherSkip = (double)((Vector2)(ref val)).LengthSquared() >= halfStrength * halfStrength;
					}
					if (!ditherSkip)
					{
						action(x, y);
					}
				}
			}
			int strengthScale = (int)(strength / 50.0) + 1;
			stepsRemaining -= (float)strengthScale;
			position += velocity;
			for (int i = 0; i < strengthScale; i++)
			{
				position += velocity;
				velocity += Utils.RandomVector2(rand, -0.5f, 0.5f);
			}
			velocity += Utils.RandomVector2(rand, -0.5f, 0.5f);
			velocity = Vector2.Clamp(velocity, -Vector2.One, Vector2.One);
		}
	}

	/// <summary>
	/// Not-so-random, better parametrized version of <see cref="M:Terraria.WorldGen.digTunnel(System.Double,System.Double,System.Double,System.Double,System.Int32,System.Int32,System.Boolean)" />
	/// </summary>
	public static void CustomDigTunnel(Point origin, Point destination, int width, int clearanceBothEnds = 0, float funnelWidthRatio = 0f, bool fillWithLiquid = false, UnifiedRandom rand = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		if (width <= 0)
		{
			throw new ArgumentOutOfRangeException("width", "must be > 0");
		}
		HashSet<Point> traversedPoints = new HashSet<Point>();
		Vector2 start = Utils.ToWorldCoordinates(origin, 8f, 8f);
		Vector2 end = Utils.ToWorldCoordinates(destination, 8f, 8f);
		Vector2 direction = end - start;
		if (direction == Vector2.Zero)
		{
			return;
		}
		((Vector2)(ref direction)).Normalize();
		start -= direction * (float)clearanceBothEnds * 16f;
		end += direction * (float)clearanceBothEnds * 16f;
		direction = end - start;
		float length = ((Vector2)(ref direction)).Length();
		float traversedLength = 0f;
		((Vector2)(ref direction)).Normalize();
		float origWorldWidth = 16 * width;
		int randCounter = 0;
		int randCounterMax = 6;
		Vector2 current = start;
		int worldSteps = 7;
		while (true)
		{
			float ratio = traversedLength / length;
			float funnelProgress = Math.Max(0f, 1f - (ratio + 0.5f));
			float num = (1f + funnelWidthRatio * funnelProgress) * origWorldWidth;
			bool reachedEnd = length - traversedLength < (float)worldSteps;
			if (reachedEnd)
			{
				current = end;
			}
			Vector2 val = direction;
			Vector2 val2 = default(Vector2);
			Vector2 directionLeft = Utils.RotatedBy(val, -1.5707963705062866, val2);
			Vector2 directionRight = -directionLeft;
			float worldWidth = num;
			float widthOffset = 0f;
			if (rand != null)
			{
				float randRange = worldWidth / 10f;
				if (Utils.NextBool(rand, 15))
				{
					randCounter += Main.rand.Next(1, 3);
					randCounter %= randCounterMax;
				}
				widthOffset = 2f * randRange * (float)Math.Sin((float)randCounter / (float)randCounterMax * ((float)Math.PI * 2f));
			}
			float halfWorldWidth = worldWidth / 2f;
			Vector2 val3 = current + (halfWorldWidth + widthOffset / 2f) * directionLeft;
			Vector2 sideEnd = val3 + (worldWidth + widthOffset) * directionRight;
			Vector2 sideCurrent = val3;
			while (true)
			{
				val2 = sideCurrent - sideEnd;
				bool reachedSideEnd = ((Vector2)(ref val2)).LengthSquared() < (float)(worldSteps * worldSteps);
				if (reachedSideEnd)
				{
					sideCurrent = sideEnd;
				}
				Point currentPoint = Utils.ToTileCoordinates(sideCurrent);
				if (traversedPoints.Contains(currentPoint))
				{
					if (reachedSideEnd)
					{
						break;
					}
				}
				else
				{
					traversedPoints.Add(currentPoint);
					if (WorldGen.CanKillTile(currentPoint.X, currentPoint.Y))
					{
						Tile tile = ((Tilemap)(ref Main.tile))[currentPoint];
						((Tile)(ref tile)).HasTile = false;
						if (fillWithLiquid)
						{
							((Tile)(ref tile)).LiquidAmount = byte.MaxValue;
						}
					}
					if (reachedSideEnd)
					{
						break;
					}
				}
				sideCurrent += (float)worldSteps * directionRight;
			}
			if (!reachedEnd)
			{
				current += (float)worldSteps * direction;
				traversedLength += (float)worldSteps;
				continue;
			}
			break;
		}
	}
}
