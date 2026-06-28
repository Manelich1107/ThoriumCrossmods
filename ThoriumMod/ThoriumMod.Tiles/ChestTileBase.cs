using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class ChestTileBase : ModTile
{
	/// <summary>
	/// Has to be modded
	/// </summary>
	public abstract int PlacedItemType { get; }

	/// <summary>
	/// The key used to open this chest. -1 by default, which makes it not count as an unlockable chest
	/// </summary>
	public virtual int KeyItemType => -1;

	/// <summary>
	/// Chests naturally generating in the world (gold, shadow, but not dungeon ones) and lunar fragment chests have custom color
	/// </summary>
	public virtual Color MapColor => new Color(174, 129, 92);

	public bool IsUnlockable => KeyItemType > -1;

	public sealed override void SetStaticDefaults()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileContainer[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.BasicChest[((ModBlockType)this).Type] = true;
		Sets.IsAContainer[((ModBlockType)this).Type] = true;
		Sets.AvoidedByNPCs[((ModBlockType)this).Type] = true;
		Sets.InteractibleByNPCs[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook((Func<int, int, int, int, int, int, int>)Chest.FindEmptyChest, -1, 0, true);
		TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook((Func<int, int, int, int, int, int, int>)Chest.AfterPlacement_Hook, -1, 0, false);
		TileObjectData.newTile.AnchorInvalidTiles = new int[5] { 127, 138, 664, 665, 484 };
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.AnchorBottom = new AnchorData((AnchorType)11, TileObjectData.newTile.Width, 0);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 21 };
		((ModTile)this).AddMapEntry(MapColor, ItemLoader.GetItem(PlacedItemType).DisplayName, (Func<string, int, int, string>)MapChestName);
		if (IsUnlockable)
		{
			((ModTile)this).AddMapEntry(MapColor, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "MapEntry_Locked", (Func<string>)null), (Func<string, int, int, string>)MapChestName);
			((ModTile)this).RegisterItemDrop(PlacedItemType, new int[2] { 1, 2 });
		}
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override LocalizedText DefaultContainerName(int frameX, int frameY)
	{
		return Lang._mapLegendCache[MapHelper.TileToLookup((int)((ModBlockType)this).Type, (!IsUnlockable) ? (frameX / 36) : 0)];
	}

	public override ushort GetMapOption(int i, int j)
	{
		return ((ModTile)this).IsLockedChest(i, j) ? ((ushort)1) : ((ushort)0);
	}

	public override bool IsLockedChest(int i, int j)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (IsUnlockable)
		{
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			return ((Tile)(ref val)).TileFrameX / 36 == 2;
		}
		return false;
	}

	public override bool LockChest(int i, int j, ref short frameXAdjustment, ref bool manual)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref val)).TileFrameX / 36;
		if (style == 0)
		{
			frameXAdjustment += 36;
		}
		if (IsUnlockable)
		{
			return style != 2;
		}
		return false;
	}

	public static string MapChestName(string name, int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int left = i;
		int top = j;
		if (((Tile)(ref tile)).TileFrameX % 36 != 0)
		{
			left--;
		}
		if (((Tile)(ref tile)).TileFrameY != 0)
		{
			top--;
		}
		int chest = Chest.FindChest(left, top);
		if (chest != -1 && Main.chest[chest].name != string.Empty)
		{
			name = name + ": " + Main.chest[chest].name;
		}
		return name;
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		Chest.DestroyChest(i, j);
	}

	public override bool RightClick(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		Main.mouseRightRelease = false;
		int left = i;
		int top = j;
		if (((Tile)(ref tile)).TileFrameX % 36 != 0)
		{
			left--;
		}
		if (((Tile)(ref tile)).TileFrameY != 0)
		{
			top--;
		}
		player.CloseSign();
		player.SetTalkNPC(-1, false);
		Main.npcChatCornerItem = 0;
		Main.npcChatText = string.Empty;
		if (Main.editChest)
		{
			SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)null, (SoundUpdateCallback)null);
			Main.editChest = false;
			Main.npcChatText = string.Empty;
		}
		if (player.editedChestName)
		{
			NetMessage.SendData(33, -1, -1, NetworkText.FromLiteral(Main.chest[player.chest].name), player.chest, 1f, 0f, 0f, 0, 0, 0);
			player.editedChestName = false;
		}
		bool isLocked = ((ModTile)this).IsLockedChest(left, top);
		if (Main.netMode == 1 && !(IsUnlockable && isLocked))
		{
			if (left == player.chestX && top == player.chestY && player.chest != -1)
			{
				player.chest = -1;
				Recipe.FindRecipes(false);
				SoundEngine.PlaySound(ref SoundID.MenuClose, (Vector2?)null, (SoundUpdateCallback)null);
			}
			else
			{
				NetMessage.SendData(31, -1, -1, (NetworkText)null, left, (float)top, 0f, 0f, 0, 0, 0);
				Main.stackSplit = 600;
			}
		}
		else if (IsUnlockable && isLocked)
		{
			int key = KeyItemType;
			if (player.HasItemInInventoryOrOpenVoidBag(key) && Chest.Unlock(left, top) && player.ConsumeItem(key, false, true) && Main.netMode == 1)
			{
				NetMessage.SendData(52, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, 1f, (float)left, (float)top, 0, 0, 0);
			}
		}
		else
		{
			int chest = Chest.FindChest(left, top);
			if (chest != -1)
			{
				Main.stackSplit = 600;
				if (chest == player.chest)
				{
					player.chest = -1;
					SoundEngine.PlaySound(ref SoundID.MenuClose, (Vector2?)null, (SoundUpdateCallback)null);
				}
				else
				{
					SoundStyle val = ((player.chest < 0) ? SoundID.MenuOpen : SoundID.MenuTick);
					SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
					player.OpenChest(left, top, chest);
				}
				Recipe.FindRecipes(false);
			}
		}
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int left = i;
		int top = j;
		if (((Tile)(ref tile)).TileFrameX % 36 != 0)
		{
			left--;
		}
		if (((Tile)(ref tile)).TileFrameY != 0)
		{
			top--;
		}
		int chest = Chest.FindChest(left, top);
		player.cursorItemIconID = -1;
		if (chest < 0)
		{
			player.cursorItemIconText = Language.GetTextValue("LegacyChestType.0");
		}
		else
		{
			string defaultName = TileLoader.DefaultContainerName((int)((Tile)(ref tile)).TileType, (int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY);
			player.cursorItemIconText = ((Main.chest[chest].name.Length > 0) ? Main.chest[chest].name : defaultName);
			if (player.cursorItemIconText == defaultName)
			{
				player.cursorItemIconID = PlacedItemType;
				if (IsUnlockable && ((ModTile)this).IsLockedChest(left, top))
				{
					player.cursorItemIconID = KeyItemType;
				}
				player.cursorItemIconText = string.Empty;
			}
		}
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
	}

	public override void MouseOverFar(int i, int j)
	{
		((ModTile)this).MouseOver(i, j);
		Player player = Main.LocalPlayer;
		if (player.cursorItemIconText == string.Empty)
		{
			player.cursorItemIconEnabled = false;
			player.cursorItemIconID = 0;
		}
	}
}
