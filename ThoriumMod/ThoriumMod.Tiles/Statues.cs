using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.BardItems;
using ThoriumMod.NPCs;

namespace ThoriumMod.Tiles;

public class Statues : ModTile
{
	public enum Style : ushort
	{
		Minotaur,
		Destiny,
		Reject,
		MusicNote,
		AggroDummy,
		HealingDummy
	}

	public override void SetStaticDefaults()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileObsidianKill[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.IsAMechanism[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.Direction = (TileObjectDirection)1;
		TileObjectData.newTile.StyleWrapLimit = 2;
		TileObjectData.newTile.StyleMultiplier = 2;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Direction = (TileObjectDirection)2;
		TileObjectData.addAlternate(1);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(144, 148, 144), (LocalizedText)null);
		((ModTile)this).AddMapEntry(new Color(144, 148, 144), (LocalizedText)null);
		((ModTile)this).AddMapEntry(new Color(177, 92, 31), (LocalizedText)null);
		((ModTile)this).AddMapEntry(new Color(144, 148, 144), (LocalizedText)null);
		((ModTile)this).AddMapEntry(new Color(200, 35, 35), (LocalizedText)null);
		((ModTile)this).AddMapEntry(new Color(144, 148, 144), (LocalizedText)null);
		((ModBlockType)this).DustType = 1;
	}

	private static Style GetStyle(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return (Style)(((Tile)(ref val)).TileFrameY / 54);
	}

	public override ushort GetMapOption(int i, int j)
	{
		return (ushort)GetStyle(i, j);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (GetStyle(i, j) == Style.Minotaur)
		{
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			if (((Tile)(ref val)).TileFrameX >= 72)
			{
				tileFrameX -= 72;
				tileFrameY += 108;
			}
		}
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		Style style = GetStyle(i, j);
		if (style == Style.Minotaur)
		{
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			if (((Tile)(ref val)).TileFrameX >= 72)
			{
				style = Style.Reject;
			}
		}
		int dropItem = TileLoader.GetItemDropFromTypeAndStyle((int)((ModBlockType)this).Type, (int)style);
		yield return new Item(dropItem, 1, 0);
	}

	public override void HitWire(int i, int j)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		Style style = GetStyle(i, j);
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int width = 2;
		int height = 3;
		int x = i - ((Tile)(ref tile)).TileFrameX / 18 % width;
		int y = j - ((Tile)(ref tile)).TileFrameY / 18 % height;
		for (int l = x; l < x + width; l++)
		{
			for (int m = y; m < y + height; m++)
			{
				if (Wiring.running)
				{
					Wiring.SkipWire(l, m);
				}
			}
		}
		int w2 = width / 2;
		int h2 = height / 2;
		NetMessage.SendTileSquare(-1, x + w2 - 1, y + h2, 1 + w2 + h2, (TileChangeType)0);
		int spawnX = x * 16 + 16;
		int spawnY = (y + 3) * 16;
		switch (style)
		{
		case Style.Minotaur:
		{
			int npcID = ModContent.NPCType<RagingMinotaur>();
			if (Wiring.CheckMech(x, y, 30) && NPC.MechSpawn((float)spawnX, (float)spawnY, npcID))
			{
				if (!Collision.SolidTiles(x - 1, x + 2, y - 1, y + 2))
				{
					IEntitySource source = Wiring.GetNPCSource(i, j);
					NPC obj = Main.npc[NPC.NewNPC(source, spawnX, spawnY - 8, npcID, 0, 0f, 0f, 0f, 0f, 255)];
					obj.value = 0f;
					obj.npcSlots = 0f;
					obj.SpawnedFromStatue = true;
					obj.CanBeReplacedByOtherNPCs = true;
				}
				else
				{
					Vector2 position = new Vector2((float)(spawnX - 4), (float)(spawnY - 22)) - new Vector2(10f);
					Utils.PoofOfSmoke(position);
					NetMessage.SendData(106, -1, -1, (NetworkText)null, (int)position.X, position.Y, 0f, 0f, 0, 0, 0);
				}
			}
			return;
		}
		case Style.Reject:
		{
			if (!Wiring.CheckMech(x, y, 300))
			{
				break;
			}
			for (int k = 0; k < Main.maxNPCs; k++)
			{
				NPC npc = Main.npc[k];
				if (((Entity)npc).active && npc.type == 228 && NPC.downedGolemBoss && NPCLoader.CanGoToStatue(npc, true) != false)
				{
					((Entity)npc).position.X = spawnX - ((Entity)npc).width / 2;
					((Entity)npc).position.Y = spawnY - ((Entity)npc).height - 1;
					NetMessage.SendData(23, -1, -1, (NetworkText)null, k, 0f, 0f, 0f, 0, 0, 0);
					NPCLoader.OnGoToStatue(npc, true);
					break;
				}
			}
			return;
		}
		}
		switch (style)
		{
		case Style.MusicNote:
		{
			int itemType = ModContent.ItemType<InspirationNoteStatue>();
			if (Wiring.CheckMech(x, y, 60) && Item.MechSpawn((float)spawnX, (float)spawnY, itemType))
			{
				Item.NewItem(Wiring.GetNPCSource(x, y), spawnX, spawnY - 20, 0, 0, itemType, 1, false, 0, false, false);
			}
			break;
		}
		case Style.AggroDummy:
		{
			int npcID3 = ModContent.NPCType<AggroDummy>();
			if (Wiring.CheckMech(x, y, 30) && NPC.MechSpawn((float)spawnX, (float)spawnY, npcID3))
			{
				if (!Collision.SolidTiles(x - 1, x + 2, y - 1, y + 2))
				{
					IEntitySource source3 = Wiring.GetNPCSource(i, j);
					NPC obj3 = Main.npc[NPC.NewNPC(source3, spawnX, spawnY - 8, npcID3, 0, 0f, 0f, 0f, 0f, 255)];
					obj3.value = 0f;
					obj3.npcSlots = 0f;
					obj3.SpawnedFromStatue = true;
					obj3.CanBeReplacedByOtherNPCs = true;
				}
				else
				{
					Vector2 position3 = new Vector2((float)(spawnX - 4), (float)(spawnY - 22)) - new Vector2(10f);
					Utils.PoofOfSmoke(position3);
					NetMessage.SendData(106, -1, -1, (NetworkText)null, (int)position3.X, position3.Y, 0f, 0f, 0, 0, 0);
				}
			}
			break;
		}
		case Style.HealingDummy:
		{
			int npcID2 = ModContent.NPCType<HealingDummy>();
			if (Wiring.CheckMech(x, y, 30) && NPC.MechSpawn((float)spawnX, (float)spawnY, npcID2))
			{
				if (!Collision.SolidTiles(x - 1, x + 2, y - 1, y + 2))
				{
					IEntitySource source2 = Wiring.GetNPCSource(i, j);
					NPC obj2 = Main.npc[NPC.NewNPC(source2, spawnX, spawnY, npcID2, 0, 0f, 0f, 0f, 0f, 255)];
					obj2.value = 0f;
					obj2.npcSlots = 0f;
					obj2.SpawnedFromStatue = true;
					obj2.CanBeReplacedByOtherNPCs = true;
				}
				else
				{
					Vector2 position2 = new Vector2((float)(spawnX - 4), (float)(spawnY - 22)) - new Vector2(10f);
					Utils.PoofOfSmoke(position2);
					NetMessage.SendData(106, -1, -1, (NetworkText)null, (int)position2.X, position2.Y, 0f, 0f, 0, 0, 0);
				}
			}
			break;
		}
		}
	}
}
