using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Common.Configs;
using RagnarokMod.Utils;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace RagnarokMod.Common.UI;

public class VisFluxMeterUIState : UIState
{
	private const int SpriteW = 14;

	private const int SpriteH = 64;

	private const int EndcapTop = 4;

	private const int EndcapBottom = 4;

	private const int InteriorH = 56;

	private static readonly Color VisColor = new Color(230, 230, 255);

	private static readonly Color FluxColor = new Color(140, 0, 200);

	private UIImage _background;

	public override void OnInitialize()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)this).Width = new StyleDimension(14f, 0f);
		((UIElement)this).Height = new StyleDimension(64f, 0f);
		((UIElement)this).HAlign = 1f;
		((UIElement)this).VAlign = 1f;
		_background = new UIImage(ModContent.Request<Texture2D>("RagnarokMod/Gui/VisFluxMeter", (AssetRequestMode)2));
		((UIElement)_background).Width = new StyleDimension(14f, 0f);
		((UIElement)_background).Height = new StyleDimension(64f, 0f);
		((UIElement)_background).Left = StyleDimension.Empty;
		((UIElement)_background).Top = StyleDimension.Empty;
		((UIElement)_background).IgnoresMouseInteraction = true;
		((UIElement)this).Append((UIElement)(object)_background);
	}

	private void RefreshPosition()
	{
		ClientConfig cfg = ClientConfig.Instance;
		((UIElement)this).Recalculate();
	}

	public override void Draw(SpriteBatch spriteBatch)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		RagnarokModPlayer vfp = Main.LocalPlayer.GetRagnarokModPlayer();
		if (vfp.HasThaumonomicon)
		{
			RefreshPosition();
			CalculatedStyle dims = ((UIElement)this).GetDimensions();
			int intX = (int)dims.X;
			int intY = (int)dims.Y + 4;
			float visFraction = MathHelper.Clamp(vfp.Vis / Math.Max(50f, 100f), 0f, 1f);
			float fluxFraction = MathHelper.Clamp(vfp.Flux / 100f, 0f, 1f);
			int visRows = (int)(56f * visFraction);
			int fluxRows = (int)(56f * fluxFraction);
			int visStartRow = 56 - visRows;
			int fluxStartRow = Math.Max(visStartRow - fluxRows, 0);
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			if (fluxRows > 0)
			{
				int clampedFluxRows = visStartRow - fluxStartRow;
				spriteBatch.Draw(pixel, new Rectangle(intX, intY + fluxStartRow, 14, clampedFluxRows), FluxColor * 0.85f);
			}
			if (visRows > 0)
			{
				spriteBatch.Draw(pixel, new Rectangle(intX, intY + visStartRow, 14, visRows), VisColor * 0.85f);
			}
			((UIElement)this).Draw(spriteBatch);
			Rectangle val = ((CalculatedStyle)(ref dims)).ToRectangle();
			if (((Rectangle)(ref val)).Contains(Main.mouseX, Main.mouseY))
			{
				string tooltip = $"Vis:  {vfp.Vis:F1} / {50f}\nFlux: {vfp.Flux:F1} / {100f}";
				DrawTooltip(spriteBatch, tooltip, Main.mouseX + 12, Main.mouseY + 12);
			}
		}
	}

	private static void DrawTooltip(SpriteBatch sb, string text, int x, int y)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		DynamicSpriteFont font = FontAssets.MouseText.Value;
		string[] lines = text.Split('\n');
		int padding = 6;
		int lineH = (int)font.MeasureString("W").Y;
		int boxW = 0;
		string[] array = lines;
		foreach (string line in array)
		{
			int w = (int)font.MeasureString(line).X;
			if (w > boxW)
			{
				boxW = w;
			}
		}
		int boxH = lineH * lines.Length;
		if (x + boxW + padding * 2 > Main.screenWidth)
		{
			x = Main.screenWidth - boxW - padding * 2 - 2;
		}
		if (y + boxH + padding * 2 > Main.screenHeight)
		{
			y = Main.screenHeight - boxH - padding * 2 - 2;
		}
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		sb.Draw(pixel, new Rectangle(x - padding, y - padding, boxW + padding * 2, boxH + padding * 2), Color.Black * 0.75f);
		for (int j = 0; j < lines.Length; j++)
		{
			Color lineColor = (lines[j].StartsWith("Vis") ? VisColor : (lines[j].StartsWith("Flux") ? FluxColor : Color.White));
			DynamicSpriteFontExtensionMethods.DrawString(sb, font, lines[j], new Vector2((float)x, (float)(y + j * lineH)), lineColor);
		}
	}
}
