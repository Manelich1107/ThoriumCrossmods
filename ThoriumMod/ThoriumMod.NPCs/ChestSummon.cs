using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.Tracker;
using ThoriumMod.NPCs.Depths;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class ChestSummon : ModPlayer
{
	private int LastChest;

	public override void PreUpdateBuffs()
	{
		if (Main.netMode != 1)
		{
			if (((ModPlayer)this).Player.chest == -1 && LastChest >= 0 && Main.chest[LastChest] != null)
			{
				int x = Main.chest[LastChest].x;
				int y2 = Main.chest[LastChest].y;
				ChestItemSummonCheck(x, y2, ((ModPlayer)this).Player);
			}
			LastChest = ((ModPlayer)this).Player.chest;
		}
	}

	public override void UpdateAutopause()
	{
		LastChest = ((ModPlayer)this).Player.chest;
	}

	public static void ChestItemSummonCheck(int x, int y, Player player)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		if (!Main.hardMode || Main.netMode == 1)
		{
			return;
		}
		int chestIndex = Chest.FindChest(x, y);
		if (chestIndex < 0)
		{
			return;
		}
		Tile val = ((Tilemap)(ref Main.tile))[Main.chest[chestIndex].x, Main.chest[chestIndex].y];
		ushort tileType = ((Tile)(ref val)).TileType;
		val = ((Tilemap)(ref Main.tile))[Main.chest[chestIndex].x, Main.chest[chestIndex].y];
		int tileStyle = ((Tile)(ref val)).TileFrameX / 36;
		if (!Sets.BasicChest[tileType] || tileStyle == 5 || tileStyle == 6)
		{
			return;
		}
		bool hasFungusKey = false;
		bool hasFireKey = false;
		bool hasTidesKey = false;
		bool hasItems = false;
		for (int i = 0; i < 40; i++)
		{
			if (Main.chest[chestIndex].item[i] != null && Main.chest[chestIndex].item[i].type > 0)
			{
				if (hasItems || Main.chest[chestIndex].item[i].stack != 1)
				{
					return;
				}
				hasItems = true;
				if (Main.chest[chestIndex].item[i].type == ModContent.ItemType<KeyofFungus>())
				{
					hasFungusKey = true;
				}
				else if (Main.chest[chestIndex].item[i].type == ModContent.ItemType<KeyofPlight>())
				{
					hasFireKey = true;
				}
				else if (Main.chest[chestIndex].item[i].type == ModContent.ItemType<KeyofTides>())
				{
					hasTidesKey = true;
				}
				else if (Main.chest[chestIndex].item[i].type != ModContent.ItemType<SuspiciousGoldenKey>())
				{
					return;
				}
			}
		}
		if (!hasItems)
		{
			return;
		}
		bool onTempleWalls = true;
		for (int j = x; j <= x + 1; j++)
		{
			for (int k = y; k <= y + 1; k++)
			{
				Tile tile = ((Tilemap)(ref Main.tile))[j, k];
				if (((Tile)(ref tile)).WallType != 87)
				{
					onTempleWalls = false;
				}
				if (Sets.BasicChest[((Tile)(ref tile)).TileType])
				{
					((Tile)(ref tile)).HasTile = false;
				}
			}
		}
		for (int l = 0; l < 40; l++)
		{
			Main.chest[chestIndex].item[l] = new Item();
		}
		Chest.DestroyChest(x, y);
		NetMessage.SendData(34, -1, -1, (NetworkText)null, 1, (float)x, (float)y, 0f, chestIndex, 0, 0);
		NetMessage.SendTileSquare(-1, x, y, 3, (TileChangeType)0);
		int npcToSpawn = 85;
		if (hasFungusKey)
		{
			npcToSpawn = ModContent.NPCType<MyceliumMimic>();
		}
		else if (hasFireKey)
		{
			npcToSpawn = ModContent.NPCType<HellBringerMimic>();
		}
		else if (hasTidesKey)
		{
			npcToSpawn = ModContent.NPCType<SubmergedMimic>();
		}
		else if (onTempleWalls)
		{
			npcToSpawn = ModContent.NPCType<LihzardMimic>();
		}
		else if (player.ZoneSnow)
		{
			npcToSpawn = 629;
		}
		int npcIndex = NPC.NewNPC(((Entity)player).GetSource_TileInteraction(x, y, (string)null), x * 16 + 16, y * 16 + 32, npcToSpawn, 0, 0f, 0f, 0f, 0f, 255);
		((Entity)Main.npc[npcIndex]).whoAmI = npcIndex;
		Main.npc[npcIndex].GetThoriumGlobalNPC().noMedalDrop = true;
		NetMessage.SendData(23, -1, -1, (NetworkText)null, npcIndex, 0f, 0f, 0f, 0, 0, 0);
		Main.npc[npcIndex].BigMimicSpawnSmoke();
	}
}
