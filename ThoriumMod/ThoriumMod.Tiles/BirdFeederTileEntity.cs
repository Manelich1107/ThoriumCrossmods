using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using ThoriumMod.BuilderToggles;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public abstract class BirdFeederTileEntity : ModTileEntity
{
	public const int ItemConsumeAmountSeeds = 5;

	public const int ItemConsumeAmountFruit = 1;

	public const int ProcessingTimeInTicks = 54030;

	private const int EasterEggTimeInTicks = 108060;

	public int placedItem;

	public int resultItem;

	public BirdFeederStage stage;

	public BirdFeederStage processingStage;

	public double timer;

	public int timerBubble;

	public static int ItemConsumeTypeSeeds => 283;

	public abstract int TileType { get; }

	/// <summary>
	/// Which fruits come from seeds
	/// </summary>
	public static Dictionary<BirdFeederBiome, HashSet<int>> BiomeToFruits { get; private set; }

	public static Dictionary<int, BirdFeederBiome> FruitToBiome { get; private set; }

	public static Dictionary<int, Condition> FruitToCondition { get; private set; }

	public static HashSet<int> AllFruits { get; private set; }

	/// <summary>
	/// Which birds escape from harvesting the produce
	/// </summary>
	public static Dictionary<BirdFeederBiome, HashSet<int>> BiomeToBirds { get; private set; }

	/// <summary>
	/// Which potion comes from harvesting the produce
	/// </summary>
	public static Dictionary<BirdFeederBiome, HashSet<int>> BiomeToPotions { get; private set; }

	public static Dictionary<int, Condition> PotionToCondition { get; private set; }

	public static void InitData()
	{
		BiomeToFruits = new Dictionary<BirdFeederBiome, HashSet<int>>();
		FruitToBiome = new Dictionary<int, BirdFeederBiome>();
		FruitToCondition = new Dictionary<int, Condition>();
		AllFruits = new HashSet<int>();
		BiomeToBirds = new Dictionary<BirdFeederBiome, HashSet<int>>();
		BiomeToPotions = new Dictionary<BirdFeederBiome, HashSet<int>>();
		PotionToCondition = new Dictionary<int, Condition>();
	}

	public static void UnloadData()
	{
		BiomeToFruits = null;
		FruitToBiome = null;
		FruitToCondition = null;
		AllFruits = null;
		BiomeToBirds = null;
		BiomeToPotions = null;
		PotionToCondition = null;
	}

	public static void SetData()
	{
		if (BiomeToFruits.Count <= 0)
		{
			AddFruitsToBiome(BirdFeederBiome.Forest, 4009, 4293, 4282, 4290, 4291);
			AddFruitsToBiome(BirdFeederBiome.Forest, Condition.DownedGoblinArmy, ModContent.ItemType<Aril>(), ModContent.ItemType<Lychee>());
			AddFruitsToBiome(BirdFeederBiome.Snow, 4295, 4286);
			AddFruitsToBiome(BirdFeederBiome.Snow, Condition.DownedEverscream, ModContent.ItemType<Cranberry>(), ModContent.ItemType<Raspberry>());
			int[] obj = new int[6] { 4289, 4284, 4285, 4296, 0, 0 };
			obj[4] = ModContent.ItemType<Fig>();
			obj[5] = ModContent.ItemType<Tamarind>();
			AddFruitsToBiome(BirdFeederBiome.Evil, obj);
			AddFruitsToBiome(BirdFeederBiome.Evil, Condition.DownedPlantera, ModContent.ItemType<Soursop>(), ModContent.ItemType<Mangosteen>());
			AddFruitsToBiome(BirdFeederBiome.Ocean, 4287, 4283);
			AddFruitsToBiome(BirdFeederBiome.Jungle, 4292, 4294);
			AddFruitsToBiome(BirdFeederBiome.Underworld, 5277, 5278);
			AddFruitsToBiome(BirdFeederBiome.Underworld, Condition.Hardmode, ModContent.ItemType<Kumquat>(), ModContent.ItemType<Persimmon>());
			AddFruitsToBiome(BirdFeederBiome.Hallow, Condition.Hardmode, 4288, 4297);
			BiomeToBirds[BirdFeederBiome.Forest] = new HashSet<int> { 74 };
			BiomeToBirds[BirdFeederBiome.Snow] = new HashSet<int> { 297 };
			BiomeToBirds[BirdFeederBiome.Evil] = new HashSet<int> { 611 };
			BiomeToBirds[BirdFeederBiome.Ocean] = new HashSet<int> { 602 };
			BiomeToBirds[BirdFeederBiome.Jungle] = new HashSet<int> { 672, 671 };
			BiomeToBirds[BirdFeederBiome.Underworld] = new HashSet<int> { 298 };
			BiomeToBirds[BirdFeederBiome.Hallow] = new HashSet<int> { 677 };
			AddPotionsToBiome(BirdFeederBiome.Forest, 303, 2324, 2346, 295, 304, 292, 2322, 299, 289, 298, 290);
			AddPotionsToBiome(BirdFeederBiome.Snow, 2325, 2329, 2326, 2359);
			AddPotionsToBiome(BirdFeederBiome.Snow, ModContent.ItemType<EarwormPotion>());
			AddPotionsToBiome(BirdFeederBiome.Evil, 300, 2323, 301);
			AddPotionsToBiome(BirdFeederBiome.Evil, ThoriumConditions.WorldIsCrimsonOrHardmode, 2347);
			AddPotionsToBiome(BirdFeederBiome.Evil, ThoriumConditions.WorldIsCorruptionOrHardmode, 2349);
			AddPotionsToBiome(BirdFeederBiome.Evil, ModContent.ItemType<FrenzyPotion>(), ModContent.ItemType<BloodPotion>());
			AddPotionsToBiome(BirdFeederBiome.Ocean, 2356, 2354, 2327, 291, 2355, 302);
			AddPotionsToBiome(BirdFeederBiome.Ocean, ModContent.ItemType<AquaPotion>(), ModContent.ItemType<CreativityPotion>(), ModContent.ItemType<GlowingPotion>());
			AddPotionsToBiome(BirdFeederBiome.Jungle, 2344, 297, 294, 293, 296, 2328);
			AddPotionsToBiome(BirdFeederBiome.Underworld, 305, 2348, 288);
			AddPotionsToBiome(BirdFeederBiome.Underworld, ModContent.ItemType<ArtilleryPotion>(), ModContent.ItemType<AssassinPotion>(), ModContent.ItemType<BouncingFlamePotion>(), ModContent.ItemType<ConflagrationPotion>(), ModContent.ItemType<WarmongerPotion>());
			AddPotionsToBiome(BirdFeederBiome.Hallow, 2345);
			AddPotionsToBiome(BirdFeederBiome.Hallow, ModContent.ItemType<ArcanePotion>(), ModContent.ItemType<HolyPotion>(), ModContent.ItemType<KineticPotion>(), ModContent.ItemType<InspirationReachPotion>());
		}
	}

	public static void AddPotionsToBiome(BirdFeederBiome biome, params int[] items)
	{
		AddPotionsToBiome(biome, null, items);
	}

	public static void AddPotionsToBiome(BirdFeederBiome biome, Condition condition, params int[] items)
	{
		foreach (int potion in items)
		{
			if (!BiomeToPotions.ContainsKey(biome))
			{
				BiomeToPotions[biome] = new HashSet<int>();
			}
			BiomeToPotions[biome].Add(potion);
			if (condition != (Condition)null)
			{
				PotionToCondition[potion] = condition;
			}
		}
	}

	public static void AddFruitsToBiome(BirdFeederBiome biome, params int[] items)
	{
		AddFruitsToBiome(biome, null, items);
	}

	public static void AddFruitsToBiome(BirdFeederBiome biome, Condition condition, params int[] items)
	{
		foreach (int fruit in items)
		{
			FruitToBiome[fruit] = biome;
			if (!BiomeToFruits.ContainsKey(biome))
			{
				BiomeToFruits[biome] = new HashSet<int>();
			}
			BiomeToFruits[biome].Add(fruit);
			AllFruits.Add(fruit);
			if (condition != (Condition)null)
			{
				FruitToCondition[fruit] = condition;
			}
		}
	}

	public override bool IsTileValidForEntity(int x, int y)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[x, y];
		if (((Tile)(ref tile)).HasTile)
		{
			return ((Tile)(ref tile)).TileType == TileType;
		}
		return false;
	}

	public override void NetPlaceEntityAttempt(int x, int y)
	{
		if (!BirdFeederTile.CanPlaceInWorld(x, y, TileType))
		{
			RejectPlacementFromNet(x, y);
			return;
		}
		int ID = ((ModTileEntity)this).Place(x, y);
		NetMessage.SendData(86, -1, -1, (NetworkText)null, ID, (float)x, (float)y, 0f, 0, 0, 0);
	}

	private static void RejectPlacementFromNet(int x, int y)
	{
		WorldGen.KillTile(x, y, false, false, false);
		if (Main.netMode == 2)
		{
			NetMessage.SendData(17, -1, -1, (NetworkText)null, 0, (float)x, (float)y, 0f, 0, 0, 0);
		}
	}

	public static int PlacementPreviewHook_CheckIfCanPlace(int x, int y, int type, int style = 0, int direction = 1, int alternate = 0)
	{
		return (!BirdFeederTile.CanPlaceInWorld(x, y, type)) ? 1 : 0;
	}

	public override int Hook_AfterPlacement(int i, int j, int type, int style, int direction, int alternate)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Point16 tileOrigin = default(Point16);
		((Point16)(ref tileOrigin))._002Ector(0, 0);
		int width = 2;
		int height = 3;
		TileObjectData data = TileObjectData.GetTileData(TileType, 0, 0);
		if (data != null)
		{
			tileOrigin = data.Origin;
			width = data.Width;
			height = data.Height;
		}
		int topLeftX = i - tileOrigin.X;
		int topLeftY = j - tileOrigin.Y;
		if (Main.netMode != 2)
		{
			ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
			if (!thoriumPlayer.birdFeederPlacedManually)
			{
				thoriumPlayer.birdFeederPlacedManually = true;
				((BuilderToggle)ModContent.GetInstance<BirdFeederSeedToggle>()).CurrentState = 1;
			}
		}
		if (Main.netMode == 1)
		{
			NetMessage.SendTileSquare(Main.myPlayer, topLeftX, topLeftY, width, height, (TileChangeType)0);
			NetMessage.SendData(87, -1, -1, (NetworkText)null, topLeftX, (float)topLeftY, (float)((ModTileEntity)this).Type, 0f, 0, 0, 0);
			return -1;
		}
		return ((ModTileEntity)this).Place(topLeftX, topLeftY);
	}

	public override void SaveData(TagCompound tag)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		tag.Add("stage", (object)(byte)stage);
		tag.Add("processingStage", (object)(byte)processingStage);
		tag.Add("timer", (object)(int)timer);
		tag.Add("placedItem", (object)new Item(placedItem, 1, 0));
		tag.Add("resultItem", (object)new Item(resultItem, 1, 0));
	}

	public override void LoadData(TagCompound tag)
	{
		stage = (BirdFeederStage)tag.GetByte("stage");
		processingStage = (BirdFeederStage)tag.GetByte("processingStage");
		timer = tag.GetInt("timer");
		placedItem = tag.Get<Item>("placedItem").type;
		resultItem = tag.Get<Item>("resultItem").type;
	}

	public override void NetSend(BinaryWriter writer)
	{
		byte b = (byte)((uint)(stage & BirdFeederStage.Finished) | ((uint)(processingStage & BirdFeederStage.Finished) << 2));
		writer.Write(b);
		writer.Write(timer);
		writer.Write7BitEncodedInt(placedItem);
		writer.Write7BitEncodedInt(resultItem);
	}

	public override void NetReceive(BinaryReader reader)
	{
		byte b = reader.ReadByte();
		stage = (BirdFeederStage)(b & 3);
		processingStage = (BirdFeederStage)((b >> 2) & 3);
		timer = reader.ReadDouble();
		placedItem = reader.Read7BitEncodedInt();
		resultItem = reader.Read7BitEncodedInt();
	}

	public override void OnKill()
	{
		if (Main.netMode == 1)
		{
			return;
		}
		int itemType = 0;
		int itemStack = 0;
		int npcType = 0;
		switch (stage)
		{
		case BirdFeederStage.ProcessingSeeds:
			itemType = placedItem;
			itemStack = 5;
			break;
		case BirdFeederStage.ProcessingFruits:
			itemType = placedItem;
			itemStack = 1;
			break;
		case BirdFeederStage.Finished:
			itemType = resultItem;
			itemStack = 1;
			if (!TryGetBird(placedItem, out npcType))
			{
				TryGetBird(resultItem, out npcType);
			}
			break;
		}
		if (itemType > 0 && itemStack > 0)
		{
			Item.NewItem(WorldGen.GetItemSource_FromTileBreak((int)((TileEntity)this).Position.X, (int)((TileEntity)this).Position.Y), ((TileEntity)this).Position.X * 16, ((TileEntity)this).Position.Y * 16, 36, 36, itemType, itemStack, false, 0, false, false);
		}
		if (npcType > 0)
		{
			SpawnBird(((TileEntity)this).Position.X, ((TileEntity)this).Position.Y, npcType);
		}
	}

	public static bool TryGetBird(int fruit, out int value)
	{
		value = 0;
		if (FruitToBiome.TryGetValue(fruit, out var biome) && BiomeToBirds.TryGetValue(biome, out var birds))
		{
			value = Utils.Next<int>(Main.rand, birds.ToArray());
		}
		return value != 0;
	}

	public static void SpawnBird(int x, int y, int npcType)
	{
		if (Main.netMode == 1)
		{
			ThoriumNetHandler.BirdFeederSpawnBirdSend(x, y, npcType);
			return;
		}
		int spawnX = x * 16 + 16;
		int spawnY = y * 16 + 16;
		NPC npc = NPC.NewNPCDirect(WorldGen.GetItemSource_FromTileBreak(x, y), spawnX, spawnY + 8, npcType, 0, 0f, 0f, 0f, 0f, 255);
		if (((Entity)npc).whoAmI < Main.maxNPCs)
		{
			((Entity)npc).velocity.Y = 5f;
			npc.value = 0f;
			npc.npcSlots = 0f;
			npc.SpawnedFromStatue = true;
			npc.CanBeReplacedByOtherNPCs = true;
		}
	}

	public override void Update()
	{
		if (stage == BirdFeederStage.Empty || stage == BirdFeederStage.Finished)
		{
			timer = 0.0;
		}
		if (timer > 0.0)
		{
			timer += Main.desiredWorldTilesUpdateRate;
			if (timer > 54030.0 && Main.dayTime)
			{
				HandleFinish();
			}
		}
	}

	private void HandleFinish()
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		timer = 0.0;
		processingStage = stage;
		stage = BirdFeederStage.Finished;
		BirdFeederBiome biome;
		HashSet<int> potions;
		if (processingStage == BirdFeederStage.ProcessingSeeds && EasterEgg())
		{
			processingStage = BirdFeederStage.Empty;
			stage = BirdFeederStage.Empty;
		}
		else if (processingStage == BirdFeederStage.ProcessingSeeds)
		{
			int attempts = 0;
			int maxAttempts = 1000;
			Condition cond;
			do
			{
				resultItem = Utils.Next<int>(Main.rand, AllFruits.ToArray());
				attempts++;
			}
			while (attempts < maxAttempts && FruitToCondition.TryGetValue(resultItem, out cond) && !cond.IsMet());
		}
		else if (processingStage == BirdFeederStage.ProcessingFruits && FruitToBiome.TryGetValue(placedItem, out biome) && BiomeToPotions.TryGetValue(biome, out potions))
		{
			int attempts2 = 0;
			int maxAttempts2 = 1000;
			Condition cond2;
			do
			{
				resultItem = Utils.Next<int>(Main.rand, potions.ToArray());
				attempts2++;
			}
			while (attempts2 < maxAttempts2 && PotionToCondition.TryGetValue(resultItem, out cond2) && !cond2.IsMet());
		}
		int i = ((TileEntity)this).Position.X;
		int j = ((TileEntity)this).Position.Y;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		TileObjectData data = TileObjectData.GetTileData(tile);
		int topLeftX = i - ((Tile)(ref tile)).TileFrameX / 18 % data.Width;
		int topLeftY = j - ((Tile)(ref tile)).TileFrameY / 18 % data.Height;
		BirdFeederTile.UpdateTileAndEntity(topLeftX, topLeftY, stage, this);
	}

	private bool EasterEgg()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumMiscSystem.BirdFeederEasterEggTimer != 0)
		{
			return false;
		}
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector((float)(((TileEntity)this).Position.X * 16), (float)(((TileEntity)this).Position.Y * 16));
		int whoAmI = Player.FindClosest(position, 1, 1);
		if (whoAmI < 255 && ((Entity)Main.player[whoAmI]).active)
		{
			Rectangle hitbox = ((Entity)Main.player[whoAmI]).Hitbox;
			if (((Rectangle)(ref hitbox)).Intersects(Utils.CenteredRectangle(position, new Vector2(1920f, 1080f))))
			{
				return false;
			}
		}
		int seedProcessingBirdFeederCount = 0;
		foreach (TileEntity entity in TileEntity.ByID.Values)
		{
			if (BirdFeederTile.IsBirdFeederTileEntity.Contains(entity.type) && entity is BirdFeederTileEntity { stage: BirdFeederStage.ProcessingSeeds })
			{
				seedProcessingBirdFeederCount++;
			}
		}
		if (!Utils.NextBool(Main.rand, 30 + (int)Math.Pow(5 + seedProcessingBirdFeederCount, 2.0)))
		{
			return false;
		}
		int originX = ((TileEntity)this).Position.X;
		int originY = ((TileEntity)this).Position.Y + 2;
		int maxOffsetX = 20;
		Tile tileLeft = ((Tilemap)(ref Main.tile))[originX - 1, originY];
		if (!((Tile)(ref tileLeft)).HasTile || !BirdFeederTile.IsBirdFeeder.Contains(((Tile)(ref tileLeft)).TileType))
		{
			Tile tileRight = ((Tilemap)(ref Main.tile))[originX + 2, originY];
			if (!((Tile)(ref tileRight)).HasTile || !BirdFeederTile.IsBirdFeeder.Contains(((Tile)(ref tileRight)).TileType))
			{
				goto IL_01f0;
			}
		}
		int direction = Utils.ToDirectionInt(Utils.NextBool(Main.rand));
		for (int dir = 1; dir < maxOffsetX; dir++)
		{
			int offsetX = originX + dir * direction;
			if (!WorldGen.InWorld(offsetX, originY, 0))
			{
				return false;
			}
			Tile tileNext = ((Tilemap)(ref Main.tile))[offsetX, originY];
			if (!((Tile)(ref tileNext)).HasTile || !BirdFeederTile.IsBirdFeeder.Contains(((Tile)(ref tileNext)).TileType))
			{
				originX = offsetX - direction;
				break;
			}
		}
		goto IL_01f0;
		IL_01f0:
		TileObject val = default(TileObject);
		for (int k = 1; k < 4; k++)
		{
			for (int y = -k; y <= k; y++)
			{
				for (int x = -k; x <= k; x++)
				{
					if (x != -k && x != k && y != -k && y != k)
					{
						continue;
					}
					int pointX = originX + x;
					int pointY = originY + y;
					if (WorldGen.SolidTileAllowBottomSlope(pointX, pointY) && Main.netMode != 1 && TileObject.CanPlace(pointX, pointY - 1, 567, 0, 1, ref val, true, (int?)null, false) && WorldGen.PlaceTile(pointX, pointY - 1, 567, false, false, -1, Main.rand.Next(5)))
					{
						if (Main.netMode == 2)
						{
							NetMessage.SendTileSquare(-1, pointX, pointY - 2, 1, 2, (TileChangeType)0);
						}
						ThoriumMiscSystem.BirdFeederEasterEggTimer = 108060;
						return true;
					}
				}
			}
		}
		return false;
	}
}
