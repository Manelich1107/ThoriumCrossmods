using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

internal class InCombatGauge : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	public LocalizedText InCombatText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InCombatGauge.InCombat", (Func<string>)null);

	public LocalizedText OutOfCombatText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InCombatGauge.OutOfCombat", (Func<string>)null);

	public int skyX;

	public int skyY;

	public int treeX = 1;

	public int treeY;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/InCombatGauge_Sheet", (AssetRequestMode)1));

	public InCombatGauge()
		: base("ThoriumMod: Combat Icon", (InterfaceScaleType)1)
	{
	}

	protected override bool DrawSelf()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || !ThoriumConfigClient.Instance.ShowCombatStatusIcon || Main.ingameOptionsWindow || Main.inFancyUI || Main.playerInventory)
		{
			return true;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		Texture2D backTexture = SheetAsset.Value;
		Rectangle backFrame = Utils.Frame(backTexture, 4, 25, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(backFrame) / 2f;
		Vector2 backSize = Utils.Size(backFrame);
		Color color = Color.White;
		int inspirationOffset = 0;
		if (ThoriumConfigClient.Instance.MoveInspirationWheelToTop)
		{
			inspirationOffset = -80;
		}
		int minimapOffset = 292;
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector((float)(500 + inspirationOffset + Main.screenWidth - (533 + minimapOffset)), 47.5f);
		if (thoriumPlayer.OutOfCombat)
		{
			int styleBump = 1;
			Color biomeTint = default(Color);
			((Color)(ref biomeTint))._002Ector(255, 255, 255, 255);
			if (player.ZoneOverworldHeight && player.ZoneDesert)
			{
				skyX = 0;
				skyY = 3;
				styleBump += 2;
			}
			else if (player.ZoneOverworldHeight && player.ZoneCrimson)
			{
				((Color)(ref biomeTint))._002Ector(255, 210, 210, 255);
				skyX = 0;
				skyY = 4;
				styleBump += 4;
			}
			else if (player.ZoneOverworldHeight && player.ZoneCorrupt)
			{
				((Color)(ref biomeTint))._002Ector(200, 180, 255, 255);
				skyX = 0;
				skyY = 5;
				styleBump += 6;
			}
			else if (player.ZoneOverworldHeight && player.ZoneJungle)
			{
				skyX = 0;
				skyY = 6;
				styleBump += 8;
			}
			else if (player.ZoneOverworldHeight && player.ZoneGraveyard)
			{
				((Color)(ref biomeTint))._002Ector(50, 50, 50, 255);
				skyX = 0;
				skyY = 7;
				styleBump += 16;
			}
			else if (player.ZoneOverworldHeight && player.ZoneGlowshroom)
			{
				((Color)(ref biomeTint))._002Ector(125, 150, 125, 255);
				skyX = 0;
				skyY = 9;
				styleBump += 18;
			}
			else if (player.ZoneOverworldHeight && player.ZoneBeach)
			{
				skyX = 0;
				skyY = 3;
				styleBump += 10;
			}
			else if (player.ZoneOverworldHeight && player.ZoneSnow)
			{
				skyX = 0;
				skyY = 3;
				styleBump += 12;
			}
			else if (player.ZoneOverworldHeight && player.ZoneHallow)
			{
				skyX = 0;
				skyY = 8;
				styleBump += 14;
			}
			else if (player.ZoneOverworldHeight)
			{
				skyX = 0;
				skyY = 2;
				styleBump = styleBump;
			}
			else
			{
				skyX = 0;
				skyY = 2;
				styleBump = styleBump;
			}
			backFrame.X = backFrame.Width * skyX;
			backFrame.Y = backFrame.Height * skyY;
			Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			backFrame.X = backFrame.Width * 2;
			backFrame.Y = backFrame.Height * thoriumPlayer.uiOutCombatDetailValue;
			Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, biomeTint, 0f, origin, 1f, (SpriteEffects)0, 0f);
			backFrame.X = backFrame.Width * 3;
			backFrame.Y = backFrame.Height * thoriumPlayer.uiOutCombatDetail2Value;
			Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, biomeTint, 0f, origin, 1f, (SpriteEffects)0, 0f);
			if (thoriumPlayer.uiOutCombatReact)
			{
				backFrame.X = backFrame.Width * treeX;
				backFrame.Y = backFrame.Height * (thoriumPlayer.uiOutCombatReactValue + styleBump);
				Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			}
			else
			{
				backFrame.X = backFrame.Width * treeX;
				backFrame.Y = backFrame.Height * (treeY + styleBump);
				Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			}
			backFrame.X = 0;
			backFrame.Y = 0;
			Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		}
		else
		{
			backFrame.X = 0;
			backFrame.Y = backFrame.Height;
			Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			backFrame.X = backFrame.Width;
			backFrame.Y = 0;
			Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			backFrame.X = 0;
			backFrame.Y = 0;
			Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		}
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible || Main.mouseText)
		{
			return true;
		}
		Rectangle mouseoverFrame = Utils.CenteredRectangle(position, backSize);
		if (((Rectangle)(ref mouseoverFrame)).Contains(Main.mouseX, Main.mouseY))
		{
			thoriumPlayer.uiOutCombatReact = true;
			player.cursorItemIconEnabled = false;
			string text = ((object)((!thoriumPlayer.OutOfCombat) ? InCombatText : OutOfCombatText)).ToString();
			Main.instance.MouseTextHackZoom(text, (!thoriumPlayer.OutOfCombat) ? 4 : 0, (byte)0, (string)null);
			Main.mouseText = true;
		}
		else
		{
			thoriumPlayer.uiOutCombatReact = false;
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
