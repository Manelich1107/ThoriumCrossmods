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
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class FurnitureDresser : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolidTop[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileTable[((ModBlockType)this).Type] = true;
		Main.tileContainer[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.BasicDresser[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.newTile.Origin = new Point16(1, 1);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook((Func<int, int, int, int, int, int, int>)Chest.FindEmptyChest, -1, 0, true);
		TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook((Func<int, int, int, int, int, int, int>)Chest.AfterPlacement_Hook, -1, 0, false);
		TileObjectData.newTile.AnchorInvalidTiles = new int[5] { 127, 138, 664, 665, 484 };
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.AnchorBottom = new AnchorData((AnchorType)11, TileObjectData.newTile.Width, 0);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsTable);
		Color color = default(Color);
		((Color)(ref color))._002Ector(191, 142, 111);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<ThoriumDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<YewDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<MarineDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<LodestoneDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<PermafrostDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<PlateDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<ScarletDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<OrnateDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<ValadiumDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<CursedDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<ShadyDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<NagaDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<BloodstainedDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<EvergreenDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<GingerbreadDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<ThoriumDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<FossilDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<ThoriumDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<WhiteDwarfDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<CelestialDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<DeadwoodDresser>()).DisplayName, (Func<string, int, int, string>)MapChestName);
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 88 };
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override LocalizedText DefaultContainerName(int frameX, int frameY)
	{
		int option = frameX / 54;
		return Lang._mapLegendCache[MapHelper.TileToLookup((int)((ModBlockType)this).Type, option)];
	}

	public override void ModifySmartInteractCoords(ref int width, ref int height, ref int frameWidth, ref int frameHeight, ref int extraY)
	{
		width = 3;
		height = 1;
		extraY = 0;
	}

	public override ushort GetMapOption(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return (ushort)(((Tile)(ref val)).TileFrameX / 54);
	}

	public string MapChestName(string name, int i, int j)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		int top = j;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int num = i - ((Tile)(ref tile)).TileFrameX % 54 / 18;
		if (((Tile)(ref tile)).TileFrameY % 36 != 0)
		{
			top--;
		}
		int chest = Chest.FindChest(num, top);
		if (chest != -1 && Main.chest[chest].name != "")
		{
			name = name + ": " + Main.chest[chest].name;
		}
		return name;
	}

	public override bool RightClick(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int left = ((Tile)(ref tile)).TileFrameX / 18;
		left %= 3;
		left = i - left;
		int top = j - ((Tile)(ref tile)).TileFrameY / 18;
		if (((Tile)(ref tile)).TileFrameY == 0)
		{
			Main.CancelClothesWindow(true);
			Main.mouseRightRelease = false;
			player.CloseSign();
			player.SetTalkNPC(-1, false);
			Main.npcChatCornerItem = 0;
			Main.npcChatText = "";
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
			if (Main.netMode == 1)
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
			else
			{
				((TrackedProjectileReference)(ref player.piggyBankProjTracker)).Clear();
				((TrackedProjectileReference)(ref player.voidLensChest)).Clear();
				int chest = Chest.FindChest(left, top);
				if (chest != -1)
				{
					Main.stackSplit = 600;
					if (chest == player.chest)
					{
						player.chest = -1;
						Recipe.FindRecipes(false);
						SoundEngine.PlaySound(ref SoundID.MenuClose, (Vector2?)null, (SoundUpdateCallback)null);
					}
					else if (chest != player.chest && player.chest == -1)
					{
						player.OpenChest(left, top, chest);
						SoundEngine.PlaySound(ref SoundID.MenuOpen, (Vector2?)null, (SoundUpdateCallback)null);
					}
					else
					{
						player.OpenChest(left, top, chest);
						SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)null, (SoundUpdateCallback)null);
					}
					Recipe.FindRecipes(false);
				}
			}
		}
		else
		{
			Main.playerInventory = false;
			player.chest = -1;
			Recipe.FindRecipes(false);
			player.SetTalkNPC(-1, false);
			Main.npcChatCornerItem = 0;
			Main.npcChatText = "";
			Main.interactedDresserTopLeftX = left;
			Main.interactedDresserTopLeftY = top;
			Main.OpenClothesWindow();
		}
		return true;
	}

	public override void MouseOverFar(int i, int j)
	{
		MouseOverCombined(i, j);
		Player player = Main.LocalPlayer;
		if (player.cursorItemIconText == "")
		{
			player.cursorItemIconEnabled = false;
			player.cursorItemIconID = 0;
		}
	}

	public override void MouseOver(int i, int j)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		MouseOverCombined(i, j);
		Player player = Main.LocalPlayer;
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref val)).TileFrameY > 0)
		{
			player.cursorItemIconID = 269;
			player.cursorItemIconText = "";
		}
	}

	private void MouseOverCombined(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int top = j;
		int num = i - ((Tile)(ref tile)).TileFrameX % 54 / 18;
		if (((Tile)(ref tile)).TileFrameY % 36 != 0)
		{
			top--;
		}
		int chestIndex = Chest.FindChest(num, top);
		player.cursorItemIconID = -1;
		if (chestIndex < 0)
		{
			player.cursorItemIconText = Language.GetTextValue("LegacyDresserType.0");
		}
		else
		{
			if (Main.chest[chestIndex].name != "")
			{
				player.cursorItemIconText = Main.chest[chestIndex].name;
			}
			else
			{
				player.cursorItemIconText = TileLoader.DefaultContainerName((int)((ModBlockType)this).Type, (int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY);
			}
			if (player.cursorItemIconText == TileLoader.DefaultContainerName((int)((ModBlockType)this).Type, (int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY))
			{
				int style = ((Tile)(ref tile)).TileFrameX / 54;
				int item = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, style);
				if (item > 0)
				{
					player.cursorItemIconID = item;
					player.cursorItemIconText = "";
				}
			}
		}
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		Chest.DestroyChest(i, j);
	}
}
