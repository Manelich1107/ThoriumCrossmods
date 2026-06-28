using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class FurnitureClock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.Clock[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.Height = 5;
		TileObjectData.newTile.Origin = new Point16(0, 4);
		TileObjectData.newTile.CoordinateHeights = new int[5] { 16, 16, 16, 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(191, 142, 111), Lang.GetItemName(359));
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 104 };
	}

	public override bool RightClick(int x, int y)
	{
		ClockTimeData timeData = GetCurrentTime();
		Main.NewText(Language.GetText("Game.Time").Format(new object[1] { timeData.ToString() }), byte.MaxValue, (byte)240, (byte)20);
		return true;
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref tile)).TileFrameX / 36;
		int item = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, style);
		localPlayer.cursorItemIconID = item;
		localPlayer.cursorItemIconText = "";
		localPlayer.cursorItemIconEnabled = true;
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX / 36 == 5)
		{
			int row = ((Tile)(ref tile)).TileFrameY / 16;
			int num = ((Tile)(ref tile)).TileFrameX % 36;
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			Vector2 drawBase = new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y)) + zero;
			ClockTimeData timeData = GetCurrentTime();
			if (num == 0)
			{
				Texture2D digitsTexture = ModContent.Request<Texture2D>("ThoriumMod/Textures/PlateClock_Extra", (AssetRequestMode)2).Value;
				Vector2 drawPosTens = drawBase + new Vector2(4f, (float)(10 - row * 16));
				Vector2 drawPosOnes = drawPosTens + new Vector2(6f, 0f);
				int tens = timeData.hour / 10;
				int ones = timeData.hour % 10;
				Rectangle rectTens = Utils.Frame(digitsTexture, 5, 2, tens % 5, tens / 5, 0, 0);
				Rectangle rectOnes = Utils.Frame(digitsTexture, 5, 2, ones % 5, ones / 5, 0, 0);
				spriteBatch.Draw(digitsTexture, drawPosTens, (Rectangle?)rectTens, Color.White);
				spriteBatch.Draw(digitsTexture, drawPosOnes, (Rectangle?)rectOnes, Color.White);
			}
			else
			{
				Texture2D digitsTextureAmPm = ModContent.Request<Texture2D>("ThoriumMod/Textures/PlateClock_Extra2", (AssetRequestMode)2).Value;
				Vector2 drawPosAmPm = drawBase + new Vector2(0f, (float)(10 - row * 16));
				Rectangle rectAmPm = Utils.Frame(digitsTextureAmPm, 1, 2, 0, (!timeData.amPm) ? 1 : 0, 0, 0);
				spriteBatch.Draw(digitsTextureAmPm, drawPosAmPm, (Rectangle?)rectAmPm, Color.White);
			}
		}
	}

	private ClockTimeData GetCurrentTime()
	{
		double time = Main.time;
		if (!Main.dayTime)
		{
			time += 54000.0;
		}
		double hours = 4.5 + time / 3600.0;
		if (hours >= 24.0)
		{
			hours -= 24.0;
		}
		bool amPm = !(hours >= 12.0);
		if (hours >= 13.0)
		{
			hours -= 12.0;
		}
		if (hours < 1.0)
		{
			hours += 12.0;
		}
		int hour = (int)hours;
		int minute = (int)((hours - (double)hour) * 60.0);
		return new ClockTimeData(hour, minute, amPm);
	}
}
