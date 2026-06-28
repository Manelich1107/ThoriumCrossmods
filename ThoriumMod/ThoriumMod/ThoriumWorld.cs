using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod.Contracts;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Tiles;

namespace ThoriumMod;

public class ThoriumWorld : ModSystem
{
	public static int AquaTiles;

	public static int GraniteTiles;

	public static int MarbleTiles;

	public static int FakeWaterCandles;

	public static bool DemosGuidanceEffect;

	public static int valadiumSpawns;

	public static int lodestoneSpawns;

	public static int illumiteSpawns;

	public static int underwaterTiles;

	public static int cook1;

	public static int cook2;

	public static int cook3;

	public static int cook4;

	public static int cook5;

	public static int cook6;

	public static int cook7;

	public static int cook8;

	public static int cook9;

	public static int cook10;

	public static int cook11;

	public static int cook12;

	public static int cook13;

	public static int cook14;

	public static int cook15;

	public static int cook16;

	public static int cook17;

	public static bool thoriumXMas;

	public static bool thoriumHalloween;

	public static bool oldThoriumXMas;

	public static bool oldThoriumHalloween;

	public static bool oldVanillaXMas;

	public static bool oldVanillaHalloween;

	public static bool downedTheGrandThunderBird;

	public static bool downedFallenBeholder;

	public static bool downedPatchWerk;

	public static bool downedLich;

	public static bool downedAllMechs;

	public static bool downedQueenJellyfish;

	public static bool downedSkelly;

	public static bool downedGraniteEnergyStorm;

	public static bool downedStarScouter;

	public static bool downedThePrimordials;

	public static bool downedForgottenOne;

	public static bool downedBoreanStrider;

	public static bool downedBloom;

	public static bool downedBuriedChampion;

	public static bool downedOgre;

	public static bool downedViscount;

	public static bool downedIllusionist;

	public static bool downedFlesh;

	private bool testedModCalls;

	public static TagCompound LoadedTag { get; private set; }

	public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
	{
		AquaTiles = tileCounts[ModContent.TileType<LeakyMarineBlock>()] + tileCounts[ModContent.TileType<MossyMarineBlock>()];
		GraniteTiles = tileCounts[368];
		MarbleTiles = tileCounts[367];
		SceneMetrics sceneMetrics = Main.SceneMetrics;
		sceneMetrics.WaterCandleCount += FakeWaterCandles;
		SceneMetrics sceneMetrics2 = Main.SceneMetrics;
		sceneMetrics2.HasHeartLantern |= DemosGuidanceEffect;
		SceneMetrics sceneMetrics3 = Main.SceneMetrics;
		sceneMetrics3.HasStarInBottle |= DemosGuidanceEffect;
	}

	public override void ClearWorld()
	{
		FakeWaterCandles = 0;
		DemosGuidanceEffect = false;
		valadiumSpawns = 0;
		lodestoneSpawns = 0;
		illumiteSpawns = 0;
		cook1 = 0;
		cook2 = 0;
		cook3 = 0;
		cook4 = 0;
		cook5 = 0;
		cook6 = 0;
		cook7 = 0;
		cook8 = 0;
		cook9 = 0;
		cook10 = 0;
		cook11 = 0;
		cook12 = 0;
		cook13 = 0;
		cook14 = 0;
		cook15 = 0;
		cook16 = 0;
		cook17 = 0;
		downedTheGrandThunderBird = false;
		downedFallenBeholder = false;
		downedPatchWerk = false;
		downedLich = false;
		downedAllMechs = false;
		downedQueenJellyfish = false;
		downedSkelly = false;
		downedFlesh = false;
		downedGraniteEnergyStorm = false;
		downedStarScouter = false;
		downedThePrimordials = false;
		downedForgottenOne = false;
		downedBoreanStrider = false;
		downedBloom = false;
		downedBuriedChampion = false;
		downedOgre = false;
		downedViscount = false;
		downedIllusionist = false;
		thoriumXMas = false;
		thoriumHalloween = false;
		oldThoriumXMas = false;
		oldThoriumHalloween = false;
		oldVanillaXMas = false;
		oldVanillaHalloween = false;
		ThoriumMiscSystem.BirdFeederEasterEggTimer = 0;
		ContractVault.ResetContracts();
		LoadedTag = null;
		testedModCalls = false;
	}

	public override void SaveWorldData(TagCompound tag)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		List<string> downed = new List<string>();
		if (downedTheGrandThunderBird)
		{
			downed.Add("thunderBird");
		}
		if (downedFallenBeholder)
		{
			downed.Add("fallenBeholder");
		}
		if (downedPatchWerk)
		{
			downed.Add("patchwerk");
		}
		if (downedLich)
		{
			downed.Add("lich");
		}
		if (downedAllMechs)
		{
			downed.Add("allMechs");
		}
		if (downedQueenJellyfish)
		{
			downed.Add("jelly");
		}
		if (downedSkelly)
		{
			downed.Add("skelly");
		}
		if (downedFlesh)
		{
			downed.Add("flesh");
		}
		if (downedGraniteEnergyStorm)
		{
			downed.Add("storm");
		}
		if (downedStarScouter)
		{
			downed.Add("scout");
		}
		if (downedThePrimordials)
		{
			downed.Add("realityBreaker");
		}
		if (downedForgottenOne)
		{
			downed.Add("depthBoss");
		}
		if (downedBoreanStrider)
		{
			downed.Add("strider");
		}
		if (downedBloom)
		{
			downed.Add("bloom");
		}
		if (downedBuriedChampion)
		{
			downed.Add("champion");
		}
		if (downedOgre)
		{
			downed.Add("ogre");
		}
		if (downedViscount)
		{
			downed.Add("bat");
		}
		if (downedIllusionist)
		{
			downed.Add("illusionist");
		}
		TagCompound val = new TagCompound();
		val.Add("downed", (object)downed);
		val.Add("valadiumSpawns", (object)valadiumSpawns);
		val.Add("lodestoneSpawns", (object)lodestoneSpawns);
		val.Add("illumiteSpawns", (object)illumiteSpawns);
		val.Add("cook1", (object)cook1);
		val.Add("cook2", (object)cook2);
		val.Add("cook3", (object)cook3);
		val.Add("cook4", (object)cook4);
		val.Add("cook5", (object)cook5);
		val.Add("cook6", (object)cook6);
		val.Add("cook7", (object)cook7);
		val.Add("cook8", (object)cook8);
		val.Add("cook9", (object)cook9);
		val.Add("cook10", (object)cook10);
		val.Add("cook11", (object)cook11);
		val.Add("cook12", (object)cook12);
		val.Add("cook13", (object)cook13);
		val.Add("cook14", (object)cook14);
		val.Add("cook15", (object)cook15);
		val.Add("cook16", (object)cook16);
		val.Add("cook17", (object)cook17);
		val.Add("thoriumXMas", (object)thoriumXMas);
		val.Add("thoriumHalloween", (object)thoriumHalloween);
		val.Add("BirdFeederEasterEggTimer", (object)ThoriumMiscSystem.BirdFeederEasterEggTimer);
		val.Add("CompletedContracts", (object)ContractVault.CompletedContracts.Select((MonsterContract c) => ((object)c).GetType().Name).ToList());
		foreach (KeyValuePair<string, object> pair in val)
		{
			tag.Add(pair.Key, pair.Value);
		}
	}

	public override void LoadWorldData(TagCompound tag)
	{
		IList<string> completedContracts = tag.GetList<string>("CompletedContracts");
		foreach (MonsterContract item in from c in ContractVault.GetContracts()
			where completedContracts.Contains(((object)c).GetType().Name)
			select c)
		{
			item.IsCompleted = true;
		}
		IList<string> list = tag.GetList<string>("downed");
		downedTheGrandThunderBird = list.Contains("thunderBird");
		downedFallenBeholder = list.Contains("fallenBeholder");
		downedPatchWerk = list.Contains("patchwerk");
		downedLich = list.Contains("lich");
		downedAllMechs = list.Contains("allMechs");
		downedQueenJellyfish = list.Contains("jelly");
		downedSkelly = list.Contains("skelly");
		downedFlesh = list.Contains("flesh");
		downedGraniteEnergyStorm = list.Contains("storm");
		downedStarScouter = list.Contains("scout");
		downedThePrimordials = list.Contains("realityBreaker");
		downedForgottenOne = list.Contains("depthBoss");
		downedBoreanStrider = list.Contains("strider");
		downedBloom = list.Contains("bloom");
		downedBuriedChampion = list.Contains("champion");
		downedOgre = list.Contains("ogre");
		downedViscount = list.Contains("bat");
		downedIllusionist = list.Contains("illusionist");
		valadiumSpawns = tag.GetInt("valadiumSpawns");
		lodestoneSpawns = tag.GetInt("lodestoneSpawns");
		illumiteSpawns = tag.GetInt("illumiteSpawns");
		cook1 = tag.GetInt("cook1");
		cook2 = tag.GetInt("cook2");
		cook3 = tag.GetInt("cook3");
		cook4 = tag.GetInt("cook4");
		cook5 = tag.GetInt("cook5");
		cook6 = tag.GetInt("cook6");
		cook7 = tag.GetInt("cook7");
		cook8 = tag.GetInt("cook8");
		cook9 = tag.GetInt("cook9");
		cook10 = tag.GetInt("cook10");
		cook11 = tag.GetInt("cook11");
		cook12 = tag.GetInt("cook12");
		cook13 = tag.GetInt("cook13");
		cook14 = tag.GetInt("cook14");
		cook15 = tag.GetInt("cook15");
		cook16 = tag.GetInt("cook16");
		cook17 = tag.GetInt("cook17");
		thoriumXMas = tag.GetBool("thoriumXMas");
		thoriumHalloween = tag.GetBool("thoriumHalloween");
		ThoriumMiscSystem.BirdFeederEasterEggTimer = tag.GetInt("BirdFeederEasterEggTimer");
		LoadedTag = tag;
	}

	public override void NetReceive(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		downedTheGrandThunderBird = ((BitsByte)(ref flags))[0];
		downedFallenBeholder = ((BitsByte)(ref flags))[1];
		downedPatchWerk = ((BitsByte)(ref flags))[2];
		downedLich = ((BitsByte)(ref flags))[3];
		downedQueenJellyfish = ((BitsByte)(ref flags))[4];
		downedSkelly = ((BitsByte)(ref flags))[5];
		downedGraniteEnergyStorm = ((BitsByte)(ref flags))[6];
		downedStarScouter = ((BitsByte)(ref flags))[7];
		BitsByte flags2 = BitsByte.op_Implicit(reader.ReadByte());
		downedThePrimordials = ((BitsByte)(ref flags2))[0];
		downedForgottenOne = ((BitsByte)(ref flags2))[1];
		downedBoreanStrider = ((BitsByte)(ref flags2))[2];
		downedBloom = ((BitsByte)(ref flags2))[3];
		downedBuriedChampion = ((BitsByte)(ref flags2))[4];
		downedOgre = ((BitsByte)(ref flags2))[5];
		downedViscount = ((BitsByte)(ref flags2))[6];
		downedIllusionist = ((BitsByte)(ref flags2))[7];
		BitsByte flags3 = BitsByte.op_Implicit(reader.ReadByte());
		downedFlesh = ((BitsByte)(ref flags3))[0];
		thoriumXMas = ((BitsByte)(ref flags3))[1];
		thoriumHalloween = ((BitsByte)(ref flags3))[2];
		downedAllMechs = ((BitsByte)(ref flags))[3];
		cook1 = reader.ReadByte();
		cook2 = reader.ReadByte();
		cook3 = reader.ReadByte();
		cook4 = reader.ReadByte();
		cook5 = reader.ReadByte();
		cook6 = reader.ReadByte();
		cook7 = reader.ReadByte();
		cook8 = reader.ReadByte();
		cook9 = reader.ReadByte();
		cook10 = reader.ReadByte();
		cook11 = reader.ReadByte();
		cook12 = reader.ReadByte();
		cook13 = reader.ReadByte();
		cook14 = reader.ReadByte();
		cook15 = reader.ReadByte();
		cook16 = reader.ReadByte();
		cook17 = reader.ReadByte();
		bool isBytes = reader.ReadBoolean();
		int numberOfCompletedContracts = (isBytes ? reader.ReadByte() : reader.ReadUInt16());
		for (int i = 0; i < numberOfCompletedContracts; i++)
		{
			MonsterContract theContract = ContractVault.GetContract(isBytes ? reader.ReadByte() : reader.ReadUInt16());
			if (theContract != null)
			{
				theContract.IsCompleted = true;
			}
		}
	}

	public override void NetSend(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = downedTheGrandThunderBird;
		((BitsByte)(ref flags))[1] = downedFallenBeholder;
		((BitsByte)(ref flags))[2] = downedPatchWerk;
		((BitsByte)(ref flags))[3] = downedLich;
		((BitsByte)(ref flags))[4] = downedQueenJellyfish;
		((BitsByte)(ref flags))[5] = downedSkelly;
		((BitsByte)(ref flags))[6] = downedGraniteEnergyStorm;
		((BitsByte)(ref flags))[7] = downedStarScouter;
		writer.Write(BitsByte.op_Implicit(flags));
		BitsByte flags2 = default(BitsByte);
		((BitsByte)(ref flags2))[0] = downedThePrimordials;
		((BitsByte)(ref flags2))[1] = downedForgottenOne;
		((BitsByte)(ref flags2))[2] = downedBoreanStrider;
		((BitsByte)(ref flags2))[3] = downedBloom;
		((BitsByte)(ref flags2))[4] = downedBuriedChampion;
		((BitsByte)(ref flags2))[5] = downedOgre;
		((BitsByte)(ref flags2))[6] = downedViscount;
		((BitsByte)(ref flags2))[7] = downedIllusionist;
		writer.Write(BitsByte.op_Implicit(flags2));
		BitsByte flags3 = default(BitsByte);
		((BitsByte)(ref flags3))[0] = downedFlesh;
		((BitsByte)(ref flags3))[1] = thoriumXMas;
		((BitsByte)(ref flags3))[2] = thoriumHalloween;
		((BitsByte)(ref flags3))[3] = downedAllMechs;
		writer.Write(BitsByte.op_Implicit(flags3));
		writer.Write((byte)cook1);
		writer.Write((byte)cook2);
		writer.Write((byte)cook3);
		writer.Write((byte)cook4);
		writer.Write((byte)cook5);
		writer.Write((byte)cook6);
		writer.Write((byte)cook7);
		writer.Write((byte)cook8);
		writer.Write((byte)cook9);
		writer.Write((byte)cook10);
		writer.Write((byte)cook11);
		writer.Write((byte)cook12);
		writer.Write((byte)cook13);
		writer.Write((byte)cook14);
		writer.Write((byte)cook15);
		writer.Write((byte)cook16);
		writer.Write((byte)cook17);
		List<ushort> list = ContractVault.CompletedContracts.Select((MonsterContract c) => c.Id).ToList();
		int contractCount = list.Count;
		bool isBytes = contractCount <= 255;
		writer.Write(isBytes);
		if (isBytes)
		{
			writer.Write((byte)contractCount);
		}
		else
		{
			writer.Write((ushort)contractCount);
		}
		foreach (ushort contract in list)
		{
			if (isBytes)
			{
				writer.Write((byte)contract);
			}
			else
			{
				writer.Write(contract);
			}
		}
	}

	public override void PostUpdateWorld()
	{
		if (!testedModCalls)
		{
			testedModCalls = true;
		}
	}

	/// <summary>
	/// Toggles the given season, with respect to ongoing real season, and other corresponding season
	/// </summary>
	/// <param name="xMas">If the toggled season is xMas (false for halloween)</param>
	public static void ToggleSeason(bool xMas)
	{
		ref bool primary = ref thoriumXMas;
		ref bool secondary = ref thoriumHalloween;
		if (!xMas)
		{
			primary = ref thoriumHalloween;
			secondary = ref thoriumXMas;
		}
		bool primaryToggle = !primary;
		bool secondaryToggle = secondary;
		if (primaryToggle & secondary)
		{
			secondaryToggle = false;
		}
		if (Main.netMode == 0)
		{
			primary = primaryToggle;
			secondary = secondaryToggle;
		}
		else if (Main.netMode == 1)
		{
			bool xMas2 = (xMas ? primaryToggle : secondaryToggle);
			bool halloweenToggle = (xMas ? secondaryToggle : primaryToggle);
			ThoriumNetHandler.SendSeasons(xMas2, halloweenToggle);
		}
	}

	public override void PostWorldGen()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		int[] itemsToPlaceInDesertChest = new int[1] { ModContent.ItemType<PharaohsSlab>() };
		int itemsToPlaceInDesertChestChoice = 0;
		for (int chestIndex = 0; chestIndex < 1000; chestIndex++)
		{
			Chest chest = Main.chest[chestIndex];
			if (chest == null)
			{
				continue;
			}
			Tile val = ((Tilemap)(ref Main.tile))[chest.x, chest.y];
			if (((Tile)(ref val)).TileType != 467)
			{
				continue;
			}
			val = ((Tilemap)(ref Main.tile))[chest.x, chest.y];
			if (((Tile)(ref val)).TileFrameX != 468)
			{
				continue;
			}
			for (int inventoryIndex = 0; inventoryIndex < 40; inventoryIndex++)
			{
				if (chest.item[inventoryIndex].type == 0)
				{
					chest.item[inventoryIndex].SetDefaults(itemsToPlaceInDesertChest[itemsToPlaceInDesertChestChoice]);
					itemsToPlaceInDesertChestChoice = (itemsToPlaceInDesertChestChoice + 1) % itemsToPlaceInDesertChest.Length;
					break;
				}
			}
		}
	}
}
