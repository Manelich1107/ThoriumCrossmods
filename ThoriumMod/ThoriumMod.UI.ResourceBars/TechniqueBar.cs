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

internal class TechniqueBar : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	private Asset<Texture2D> pointsAsset;

	private Asset<Texture2D> techSheetAsset;

	public const int MAX_FADE_TIME = 35;

	public const int FADE_DELAY = 5;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/TechniqueBar_Sheet", (AssetRequestMode)1));

	public Asset<Texture2D> PointsAsset => pointsAsset ?? (pointsAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/TechniqueBar_Points", (AssetRequestMode)1));

	public Asset<Texture2D> TechSheetAsset => techSheetAsset ?? (techSheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/TechniqueBar_Sheet2", (AssetRequestMode)1));

	public static int FadeTime { get; internal set; }

	public TechniqueBar()
		: base("ThoriumMod: Technique Bar", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
		if (((ModPlayer)thoriumPlayer).Player.dead)
		{
			FadeTime = 0;
		}
		else if (thoriumPlayer.techRecharge > 0 || thoriumPlayer.techDecharge > 0 || thoriumPlayer.techPoints > 0)
		{
			FadeTime = 40;
		}
		else if (FadeTime > 0)
		{
			FadeTime--;
		}
	}

	protected override bool DrawSelf()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || FadeTime == 0)
		{
			return true;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		float alphaMult = Math.Min((float)FadeTime / 35f, 1f);
		Texture2D backTexture = SheetAsset.Value;
		Rectangle backFrame = Utils.Frame(backTexture, 1, 1, 0, 0, 0, 0);
		Vector2 backSize = Utils.Size(backFrame);
		Vector2 backOrigin = backSize / 2f;
		Texture2D techTexture = TechSheetAsset.Value;
		Texture2D pointTexture = PointsAsset.Value;
		int pointX = 20;
		int pointY = 0;
		Rectangle pointFrame = Utils.Frame(pointTexture, 1, 4, 0, 0, 0, 0);
		Vector2 pointOrigin = Utils.Size(pointFrame) / 2f;
		Vector2 position = Utils.Floor(((Entity)player).Top + new Vector2(0f, -26f + player.gfxOffY));
		Color color = Color.White * alphaMult * ThoriumConfigClient.Instance.TechniquePointOpacity;
		if (Main.playerInventory && Main.screenHeight < 1000 && (player.breath < player.breathMax || player.lavaTime < player.lavaMax))
		{
			position.Y += 20 + 20 * ((player.breathMax - 1) / 200 + 1);
		}
		position = Vector2.Transform(position - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.UIScale;
		Main.spriteBatch.Draw(backTexture, position, (Rectangle?)backFrame, color, 0f, backOrigin, 1f, (SpriteEffects)0, 0f);
		bool drawLastFilledAsDecharge = thoriumPlayer.techDecharge > 0;
		int currentPoints = thoriumPlayer.techPoints;
		Vector2 pointPos = default(Vector2);
		for (int i = 0; i < currentPoints; i++)
		{
			if (!drawLastFilledAsDecharge || i != currentPoints - 1)
			{
				pointFrame = Utils.Frame(pointTexture, 1, 4, 0, 0, 0, 0);
				((Vector2)(ref pointPos))._002Ector((float)pointX, (float)pointY);
				AdjustPosByIndex(i, ref pointPos);
				float scale = 1f + thoriumPlayer.techVisualScale;
				Main.spriteBatch.Draw(pointTexture, position + pointPos - backOrigin + pointOrigin, (Rectangle?)pointFrame, color, 0f, pointOrigin, scale, (SpriteEffects)0, 0f);
			}
		}
		if (thoriumPlayer.TechCanDisplayRecharge || (currentPoints == thoriumPlayer.techPointsMax && thoriumPlayer.techDecharge <= 0))
		{
			int cap = 1;
			if (currentPoints >= 5)
			{
				cap = 0;
			}
			Vector2 pointPos2 = default(Vector2);
			for (int j = 0; j < currentPoints + cap; j++)
			{
				if (j == currentPoints)
				{
					pointFrame = Utils.Frame(pointTexture, 1, 4, 0, 1, 0, 0);
					((Vector2)(ref pointPos2))._002Ector((float)pointX, (float)pointY);
					AdjustPosByIndex(j, ref pointPos2);
					float timerRatio = (float)thoriumPlayer.techPointsTimer / (float)thoriumPlayer.TechRechargeDuration;
					float timerRatioInvert = 1f - timerRatio;
					float colorScale = thoriumPlayer.techVisualPulse * timerRatioInvert + timerRatio;
					Main.spriteBatch.Draw(pointTexture, position + pointPos2 - backOrigin + pointOrigin, (Rectangle?)pointFrame, color * colorScale, 0f, pointOrigin, 1f, (SpriteEffects)0, 0f);
					break;
				}
			}
		}
		else if (drawLastFilledAsDecharge)
		{
			backFrame.Y = backFrame.Height * 3;
			Vector2 pointPos3 = default(Vector2);
			for (int k = 0; k < currentPoints; k++)
			{
				if (k == currentPoints - 1)
				{
					pointFrame = Utils.Frame(pointTexture, 1, 4, 0, 2, 0, 0);
					((Vector2)(ref pointPos3))._002Ector((float)pointX, (float)pointY);
					AdjustPosByIndex(k, ref pointPos3);
					float alpha = 1f;
					int ticksUntilDisappeared = thoriumPlayer.TechDechargeDuration - thoriumPlayer.techDecharge;
					int ticksBeforeDechargeFadeOut = thoriumPlayer.TicksBeforeDechargeFadeOut;
					if (ticksUntilDisappeared < ticksBeforeDechargeFadeOut)
					{
						alpha = (float)ticksUntilDisappeared / (float)ticksBeforeDechargeFadeOut;
					}
					float scale2 = 1f + thoriumPlayer.techVisualScale;
					Rectangle filledPointFrame = Utils.Frame(pointTexture, 1, 4, 0, 0, 0, 0);
					Main.spriteBatch.Draw(pointTexture, position + pointPos3 - backOrigin + pointOrigin, (Rectangle?)filledPointFrame, color * alpha, 0f, pointOrigin, scale2, (SpriteEffects)0, 0f);
					Main.spriteBatch.Draw(pointTexture, position + pointPos3 - backOrigin + pointOrigin, (Rectangle?)pointFrame, color * alpha * thoriumPlayer.techVisualPulse, 0f, pointOrigin, scale2, (SpriteEffects)0, 0f);
					break;
				}
			}
		}
		if (thoriumPlayer.techPointsMax <= 4)
		{
			int lockAmount = 5 - thoriumPlayer.techPointsMax;
			if (lockAmount > 0)
			{
				Vector2 pointPos4 = default(Vector2);
				for (int l = 0; l < lockAmount; l++)
				{
					pointFrame = Utils.Frame(pointTexture, 1, 4, 0, 3, 0, 0);
					((Vector2)(ref pointPos4))._002Ector((float)(40 + pointX), (float)pointY);
					AdjustPosByIndex(l, ref pointPos4, -10);
					Main.spriteBatch.Draw(pointTexture, position + pointPos4 - backOrigin + pointOrigin, (Rectangle?)pointFrame, color, 0f, pointOrigin, 1f, (SpriteEffects)0, 0f);
				}
			}
		}
		Rectangle techFrame = backFrame;
		techFrame.Y = techFrame.Height * (int)thoriumPlayer.techCurrent;
		techFrame.Width = backTexture.Width;
		Main.spriteBatch.Draw(techTexture, position, (Rectangle?)techFrame, color, 0f, backOrigin, 1f, (SpriteEffects)0, 0f);
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible || Main.mouseText)
		{
			return true;
		}
		Rectangle mouseoverFrame = Utils.CenteredRectangle(position, backSize);
		if (((Rectangle)(ref mouseoverFrame)).Contains(Main.mouseX, Main.mouseY))
		{
			player.cursorItemIconEnabled = false;
			string text = currentPoints + " / " + thoriumPlayer.techPointsMax;
			Main.instance.MouseTextHackZoom(text, 8, (byte)0, (string)null);
			Main.mouseText = true;
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}

	/// <summary>
	/// Adjusts the position of the currently iterated point on the UI
	/// </summary>
	/// <param name="index">Currently iterated point</param>
	/// <param name="pos">Draw pos</param>
	/// <param name="x">X offset</param>
	/// <param name="y">Y offset</param>
	private void AdjustPosByIndex(int index, ref Vector2 pos, int x = 10, int y = 8)
	{
		pos.X += index * x;
		if (index == 1 || index == 3)
		{
			pos.Y += y;
		}
	}
}
