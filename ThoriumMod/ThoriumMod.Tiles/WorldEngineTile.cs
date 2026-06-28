using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class WorldEngineTile : ModTile
{
	public const int FullHeight = 74;

	public const int ItemConsumeAmount = 5;

	public static LocalizedText NoJourneyModeText { get; private set; }

	public static LocalizedText ConsumeText { get; private set; }

	public static LocalizedText ChangeModeText { get; private set; }

	public override void SetStaticDefaults()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
		TileObjectData.newTile.CoordinateHeights = new int[4] { 16, 16, 16, 18 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AnimationFrameHeight = 74;
		((ModBlockType)this).DustType = 1;
		NoJourneyModeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "NoJourneyMode", (Func<string>)null);
		ConsumeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Consume", (Func<string>)null);
		ChangeModeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ChangeMode", (Func<string>)null);
		((ModTile)this).AddMapEntry(new Color(255, 249, 59), ((ModItem)ModContent.GetInstance<WorldEngine>()).DisplayName);
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frame = GetFrameIndexFromActiveGameMode();
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void ModifySmartInteractCoords(ref int width, ref int height, ref int frameWidth, ref int frameHeight, ref int extraY)
	{
		width = 1;
		height = 4;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 15 : 3);
	}

	public override bool RightClick(int i, int j)
	{
		ToggleDifficulty(i, j);
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		player.noThrow = 2;
		player.cursorItemIconID = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, 0);
		player.cursorItemIconEnabled = true;
		GameModeData gameModeInfo = Main.GameModeInfo;
		if (((GameModeData)(ref gameModeInfo)).IsJourneyMode)
		{
			player.cursorItemIconText = "\n\n" + ((object)NoJourneyModeText).ToString();
			return;
		}
		player.cursorItemIconText = "\n\n" + ConsumeText.Format(new object[2]
		{
			5,
			(short)75
		});
		int hoveringIndex = ((Tile)(ref tile)).TileFrameX / 18;
		if (Main.getGoodWorld)
		{
			hoveringIndex++;
		}
		GetNameAndColor(hoveringIndex, out var changeto, out var _);
		player.cursorItemIconText = player.cursorItemIconText + "\n" + ChangeModeText.Format(new object[1] { changeto });
	}

	private static void ToggleDifficulty(int i, int j)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (Main.GameMode != 3)
		{
			Player player = Main.LocalPlayer;
			Tile tile = ((Tilemap)(ref Main.tile))[i, j];
			int intendedGameMode = (((Tile)(ref tile)).TileFrameX / 18) switch
			{
				1 => 1, 
				0 => 0, 
				_ => 2, 
			};
			Dictionary<int, int> indexToConsumedStack = new Dictionary<int, int>();
			if (Main.GameMode != intendedGameMode)
			{
				indexToConsumedStack = player.CountInventoryItemIdxWithStack(75, 5);
			}
			if (indexToConsumedStack.Count > 0)
			{
				player.ConsumeItemIdxWithStack(indexToConsumedStack);
				SoundEngine.PlaySound(ref SoundID.ResearchComplete, (Vector2?)null, (SoundUpdateCallback)null);
				SetDifficulty(intendedGameMode, request: true);
			}
			else
			{
				SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)null, (SoundUpdateCallback)null);
			}
		}
	}

	public static void SetDifficulty(int difficulty, bool request)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if ((request && Main.netMode == 1) || Main.netMode == 2)
		{
			ThoriumNetHandler.SetDifficultySend(difficulty);
		}
		if (!request || Main.netMode == 0)
		{
			Main.GameMode = difficulty;
			GetNameAndColorFromActiveGameMode(out var name, out var color);
			MiscHelper.ThoriumChatMessage("WorldEngineChange", color, name);
		}
	}

	private static int GetFrameIndexFromActiveGameMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		int frame = 0;
		GameModeData gameModeInfo = Main.GameModeInfo;
		if (((GameModeData)(ref gameModeInfo)).IsJourneyMode)
		{
			frame = 3;
		}
		else if (Main.masterMode)
		{
			frame = 2;
		}
		else if (Main.expertMode)
		{
			frame = 1;
		}
		if (frame != 3 && Main.getGoodWorld && Main.GameMode != 2)
		{
			frame--;
		}
		return frame;
	}

	private static void GetNameAndColorFromActiveGameMode(out string name, out Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GameModeData gameModeInfo = Main.GameModeInfo;
		if (((GameModeData)(ref gameModeInfo)).IsJourneyMode)
		{
			name = Language.GetTextValue("UI.Creative");
			color = Main.creativeModeColor;
			return;
		}
		int gameMode = 0;
		if (Main.masterMode)
		{
			gameMode = 2;
		}
		else if (Main.expertMode)
		{
			gameMode = 1;
		}
		if (Main.getGoodWorld && Main.GameMode == 2)
		{
			gameMode++;
		}
		GetNameAndColor(gameMode, out name, out color);
	}

	private static void GetNameAndColor(int gameMode, out string name, out Color color)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		switch (gameMode)
		{
		default:
			name = Language.GetTextValue("UI.Normal");
			color = Color.White;
			break;
		case 1:
			name = Language.GetTextValue("UI.Expert");
			color = Main.mcColor;
			break;
		case 2:
			name = Language.GetTextValue("UI.Master");
			color = Main.hcColor;
			break;
		case 3:
			name = Language.GetTextValue("UI.Legendary");
			color = Main.legendaryModeColor;
			break;
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile) && Main.getGoodWorld)
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = ((((Tile)(ref tile)).TileFrameY == 0) ? 18 : 16);
			int animate = Main.tileFrame[((ModBlockType)this).Type] * ((ModTile)this).AnimationFrameHeight;
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Effect", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, ((Tile)(ref tile)).TileFrameY + animate, 16, height), Lighting.GetColor(i, j), 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}
}
