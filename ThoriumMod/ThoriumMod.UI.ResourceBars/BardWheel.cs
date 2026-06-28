using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

internal class BardWheel : InterfaceResource
{
	public const int MAX_BARD_WHEEL_FADE_TIME = 35;

	public const int BARD_WHEEL_FADE_DELAY = 5;

	private Asset<Texture2D> sheetAsset;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/BardWheel_Sheet", (AssetRequestMode)1));

	public static int BardWheelFadeTime { get; internal set; }

	public BardWheel()
		: base("ThoriumMod: Bard Resource Wheel", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		Player localPlayer = Main.LocalPlayer;
		ThoriumPlayer bard = localPlayer.GetThoriumPlayer();
		if (localPlayer.dead)
		{
			BardWheelFadeTime = 0;
		}
		else if (bard.bardResource < bard.bardResourceMax2)
		{
			BardWheelFadeTime = 40;
		}
		else if (BardWheelFadeTime > 0)
		{
			BardWheelFadeTime--;
		}
		if (ThoriumConfigClient.Instance.MoveInspirationWheelToTop)
		{
			BardWheelFadeTime = 40;
		}
	}

	protected override bool DrawSelf()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || BardWheelFadeTime == 0)
		{
			return true;
		}
		ThoriumPlayer bard = player.GetThoriumPlayer();
		float alphaMult = Math.Min((float)BardWheelFadeTime / 35f, 1f);
		Texture2D texture = SheetAsset.Value;
		Rectangle frame = Utils.Frame(texture, 7, 10, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(frame) / 2f;
		float scale = ThoriumConfigClient.Instance.InspirationWheelScale;
		Color color = Color.White * alphaMult;
		Vector2 position = default(Vector2);
		if (!ThoriumConfigClient.Instance.MoveInspirationWheelToTop)
		{
			position = Utils.Floor(((Entity)player).Top + new Vector2(0f, -60f + player.gfxOffY));
			bool adjustHeight = Main.playerInventory && Main.screenHeight < Main.maxProjectiles;
			bool extraMeter = player.breath < player.breathMax || player.lavaTime < player.lavaMax;
			if (adjustHeight)
			{
				position.Y += ((Entity)player).height + 110;
				if (ExhaustionBar.ExhaustionFadeTime > 0)
				{
					position.Y += (extraMeter ? 30 : 10);
				}
			}
			if (extraMeter)
			{
				position.Y += (adjustHeight ? (20 * ((player.breathMax - 1) / 200 + 1)) : (-40));
			}
			position = Vector2.Transform(position - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.UIScale;
			if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
			{
				((Vector2)(ref position))._002Ector((float)(Main.screenWidth / 2), (float)(Main.screenHeight / 2 - 294));
				if (Main.InGameUI.IsVisible)
				{
					position.Y = 30f;
				}
			}
		}
		else
		{
			((Vector2)(ref position))._002Ector((float)(Main.screenWidth - 800 + 500) - (float)(frame.Width / 2) * scale - 8f, 55f);
		}
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, scale, (SpriteEffects)0, 0f);
		int maxDraw = (Math.Min(20, bard.bardResourceMax) - 10) / 2;
		if (alphaMult == 1f)
		{
			frame.Y = texture.Height / 10 * 2;
			Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, scale, (SpriteEffects)0, 0f);
		}
		if (bard.bardResource == bard.bardResourceMax2)
		{
			frame.Y = texture.Height / 10;
			Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, scale, (SpriteEffects)0, 0f);
		}
		if (maxDraw > 0 && alphaMult == 1f)
		{
			frame.Y = texture.Height / 10 * 2;
			for (int i = 0; i < maxDraw; i++)
			{
				frame.Y += texture.Height / 10;
				Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, scale, (SpriteEffects)0, 0f);
			}
		}
		maxDraw += 5;
		float toDraw = Math.Min((float)Math.Min(bard.bardResource, 40) / (float)bard.bardResourceMax * (float)maxDraw, maxDraw);
		for (int j = 0; (float)j < toDraw; j++)
		{
			float colorFade = Math.Min(toDraw - (float)j, 1f);
			int sheetY = j;
			int sheetX;
			if (maxDraw <= 5 || maxDraw > 8)
			{
				int factor = (bard.bardResourceMax - 1) / 10;
				sheetX = 2 + factor - ((j + 1 <= bard.bardResourceMax - 10 * factor) ? 1 : 2);
			}
			else
			{
				sheetX = 2;
				if (j > bard.bardResourceMax - 10)
				{
					sheetY -= (bard.bardResourceMax - 9) / 2;
					sheetX--;
				}
			}
			frame = Utils.Frame(texture, 7, 10, sheetX, sheetY, 0, 0);
			Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color * colorFade, 0f, origin, scale, (SpriteEffects)0, 0f);
		}
		float extraResource = bard.bardResource - bard.bardResourceMax;
		if (extraResource > 0f)
		{
			toDraw = (float)maxDraw * Math.Min(extraResource, 10f) / 10f;
			for (int k = 0; (float)k < toDraw; k++)
			{
				bool num = extraResource > 10f;
				float colorFade2 = Math.Min(num ? ((extraResource - 10f) / (((float)(bard.bardResourceMax2 - bard.bardResourceMax) - 10f) / (float)maxDraw)) : (toDraw - (float)k), 1f);
				int sheetX = (num ? 6 : 5);
				int sheetY = k;
				if (maxDraw > 5 && maxDraw <= 8)
				{
					if (k > bard.bardResourceMax - 10)
					{
						sheetY = (sheetY - (bard.bardResourceMax - 9) / 2) * 2;
					}
				}
				else if (maxDraw <= 5)
				{
					sheetY *= 2;
				}
				extraResource -= 10f / (float)maxDraw;
				frame = Utils.Frame(texture, 7, 10, sheetX, sheetY, 0, 0);
				Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color * colorFade2, 0f, origin, scale, (SpriteEffects)0, 0f);
			}
		}
		if (Main.mouseText)
		{
			return true;
		}
		((Rectangle)(ref frame))._002Ector((int)(position.X - (float)(frame.Width / 2) * scale), (int)(position.Y - (float)(frame.Height / 2) * scale), (int)((float)frame.Width * scale), (int)((float)frame.Height * scale));
		if (((Rectangle)(ref frame)).Contains(Main.mouseX, Main.mouseY))
		{
			player.cursorItemIconEnabled = false;
			string text = bard.bardResource + "/" + bard.bardResourceMax2;
			Main.instance.MouseTextHackZoom(text, (string)null);
			Main.mouseText = true;
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		if (!ThoriumConfigClient.Instance.ShowInspirationWheel)
		{
			return -1;
		}
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
