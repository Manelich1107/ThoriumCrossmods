using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class GemLockTile : ModTile
{
	public const int NextStyleWidth = 54;

	public const int InsertedHeight = 54;

	public override void SetStaticDefaults()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Sets.FramesOnKillWall[((ModBlockType)this).Type] = true;
		Sets.AvoidedByNPCs[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.StyleWrapLimit = 36;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModBlockType)this).DustType = 7;
		((ModTile)this).AddMapEntry(new Color(120, 85, 60), (LocalizedText)null);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<AquamarineGemLock>(), Array.Empty<int>());
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref tile)).TileFrameX / 54;
		int gemLock = TileLoader.GetItemDropFromTypeAndStyle((int)((ModBlockType)this).Type, style);
		yield return new Item(gemLock, 1, 0);
		if (gemLock > 0)
		{
			int gem = SelectGem(((Tile)(ref tile)).TileFrameX);
			if (gem > 0 && ((Tile)(ref tile)).TileFrameY >= 54)
			{
				yield return new Item(gem, 1, 0);
			}
		}
	}

	public override void MouseOver(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		bool IsOn = ((Tile)(ref tile)).TileFrameY / 54 == 1;
		int gem = SelectGem(((Tile)(ref tile)).TileFrameX);
		if (gem > 0 && (IsOn || player.HasItem(gem)))
		{
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconID = gem;
		}
	}

	public override bool RightClick(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		bool IsOn = ((Tile)(ref tile)).TileFrameY / 54 == 1;
		int gem = SelectGem(((Tile)(ref tile)).TileFrameX);
		if ((!IsOn && player.selectedItem != 58 && gem > 0 && player.ConsumeItem(gem, false, false)) || IsOn)
		{
			player.GamepadEnableGrappleCooldown();
			if (Main.netMode != 1)
			{
				Toggle(i, j, !IsOn);
			}
			else
			{
				ModPacket packet = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet).Write((byte)0);
				((BinaryWriter)(object)packet).Write((short)i);
				((BinaryWriter)(object)packet).Write((short)j);
				((BinaryWriter)(object)packet).Write(!IsOn);
				packet.Send(-1, -1);
			}
		}
		return true;
	}

	public static void Toggle(int i, int j, bool turnOn)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(i, j);
		Mod mod = (Mod)(object)ThoriumMod.mod;
		if (!((Tile)(ref tile)).HasTile || ((Tile)(ref tile)).TileType != ModContent.TileType<GemLockTile>() || ((Tile)(ref tile)).TileFrameY / 54 == 1 == turnOn)
		{
			return;
		}
		int left = i - ((Tile)(ref tile)).TileFrameX % 54 / 18;
		int top = j - ((Tile)(ref tile)).TileFrameY % 54 / 18;
		for (int k = left; k < left + 3; k++)
		{
			for (int l = top; l < top + 3; l++)
			{
				Tile partTile = ((Tilemap)(ref Main.tile))[k, l];
				((Tile)(ref partTile)).TileFrameY = (short)((((Tile)(ref partTile)).TileFrameY + 54) % 108);
			}
		}
		if (!turnOn)
		{
			int gem = SelectGem(((Tile)(ref tile)).TileFrameX);
			if (gem > 0)
			{
				Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 54, 54, gem, 1, false, 0, false, false);
			}
		}
		WorldGen.SquareTileFrame(i, j, true);
		NetMessage.SendTileSquare(-1, left + 1, top + 1, 3, (TileChangeType)0);
		TripWire(left, top);
		if (Main.netMode == 2)
		{
			ModPacket packet = mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)1);
			((BinaryWriter)(object)packet).Write((short)left);
			((BinaryWriter)(object)packet).Write((short)top);
			packet.Send(-1, -1);
		}
	}

	public static void TripWire(int i, int j)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)new Vector2((float)(i * 16 + 16), (float)(j * 16 + 16)), (SoundUpdateCallback)null);
		Wiring.TripWire(i, j, 3, 3);
	}

	public static int SelectGem(short frameX)
	{
		int gem = 0;
		switch (frameX / 54)
		{
		case 0:
			gem = ModContent.ItemType<LargeOpal>();
			break;
		case 1:
		case 2:
			gem = ModContent.ItemType<LargeAquamarine>();
			break;
		case 3:
			gem = ModContent.ItemType<LargePrismite>();
			break;
		}
		return gem;
	}
}
