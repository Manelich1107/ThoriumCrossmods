using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Common.Configs;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace RagnarokMod.Common.ModSystems;

public class RiffScreenEffects : ModSystem
{
	private class RiffTint
	{
		public byte RiffType;

		public float Intensity;

		public float MaxIntensity;

		public float FadeSpeed;

		public Func<float, SpriteBatch, Texture2D, Rectangle, Rectangle, float, bool> CustomDraw;

		public Color? SimpleColor;
	}

	private static readonly Rectangle PixelSrc = new Rectangle(0, 0, 1, 1);

	private List<RiffTint> tints;

	public override void OnModLoad()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		tints = new List<RiffTint>
		{
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<ShredderRiff>(),
				MaxIntensity = 0.1f,
				FadeSpeed = 0.006f,
				SimpleColor = new Color(255, 0, 0)
			},
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<DragonRiff>(),
				MaxIntensity = 0.1f,
				FadeSpeed = 0.008f,
				SimpleColor = new Color(255, 100, 20)
			},
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<HiveMindRiff>(),
				MaxIntensity = 0.1f,
				FadeSpeed = 0.006f,
				CustomDraw = DrawHiveMindTint
			},
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<AureusRiff>(),
				MaxIntensity = 0.1f,
				FadeSpeed = 0.006f,
				CustomDraw = DrawAstralTint
			},
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<ScourgeRiff>(),
				MaxIntensity = 0.3f,
				FadeSpeed = 0.006f,
				CustomDraw = DrawScourgeStorm
			},
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<DevourerRiff>(),
				MaxIntensity = 0.1f,
				FadeSpeed = 0.006f,
				SimpleColor = new Color(180, 40, 255)
			},
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<ToxicWavesRiff>(),
				MaxIntensity = 0.25f,
				FadeSpeed = 0.006f,
				CustomDraw = DrawToxicWavesTint
			},
			new RiffTint
			{
				RiffType = RiffLoader.RiffType<InfestationRiff>(),
				MaxIntensity = 0.25f,
				FadeSpeed = 0.006f,
				CustomDraw = DrawInfestationTint
			}
		};
	}

	public override void PostUpdateEverything()
	{
		Player player = Main.LocalPlayer;
		byte activeRiff = (byte)((((Entity)player).active && !player.dead) ? player.GetRagnarokModPlayer().activeRiffType : 0);
		for (int i = 0; i < tints.Count; i++)
		{
			RiffTint t = tints[i];
			if (activeRiff == t.RiffType)
			{
				t.Intensity = MathHelper.Min(t.Intensity + t.FadeSpeed, t.MaxIntensity);
			}
			else
			{
				t.Intensity = MathHelper.Max(t.Intensity - t.FadeSpeed, 0f);
			}
		}
	}

	public override void PostDrawTiles()
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		float configScale = ModContent.GetInstance<ClientConfig>().RiffScreenEffectIntensity;
		if (configScale <= 0f)
		{
			return;
		}
		bool anyActive = false;
		for (int i = 0; i < tints.Count; i++)
		{
			if (tints[i].Intensity > 0f)
			{
				anyActive = true;
				break;
			}
		}
		if (!anyActive)
		{
			return;
		}
		SpriteBatch sb = Main.spriteBatch;
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend);
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Rectangle screen = default(Rectangle);
		((Rectangle)(ref screen))._002Ector(0, 0, Main.screenWidth, Main.screenHeight);
		float time = Main.GlobalTimeWrappedHourly;
		for (int j = 0; j < tints.Count; j++)
		{
			RiffTint t = tints[j];
			float scaledIntensity = t.Intensity * configScale;
			if (!(scaledIntensity <= 0f))
			{
				if (t.CustomDraw != null)
				{
					t.CustomDraw(scaledIntensity, sb, pixel, screen, PixelSrc, time);
				}
				else if (t.SimpleColor.HasValue)
				{
					sb.Draw(pixel, screen, (Rectangle?)PixelSrc, t.SimpleColor.Value * scaledIntensity);
				}
				if (t.CustomDraw != null)
				{
					t.CustomDraw(t.Intensity, sb, pixel, screen, PixelSrc, time);
				}
				else if (t.SimpleColor.HasValue)
				{
					sb.Draw(pixel, screen, (Rectangle?)PixelSrc, t.SimpleColor.Value * t.Intensity);
				}
			}
		}
		sb.End();
	}

	private static bool DrawHiveMindTint(float intensity, SpriteBatch sb, Texture2D pixel, Rectangle screen, Rectangle src, float time)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		sb.Draw(pixel, screen, (Rectangle?)src, new Color(40, 10, 50) * intensity);
		float breathe = MathF.Sin(time * 2.5f) * 0.5f + 0.5f;
		sb.Draw(pixel, screen, (Rectangle?)src, new Color(30, 60, 10) * intensity * breathe * 0.7f);
		float flicker = MathF.Sin(time * 7.3f) * MathF.Sin(time * 3.1f);
		if (flicker > 0.3f)
		{
			sb.Draw(pixel, screen, (Rectangle?)src, new Color(40, 35, 5) * intensity * (flicker - 0.3f) * 0.5f);
		}
		return true;
	}

	private static bool DrawAstralTint(float intensity, SpriteBatch sb, Texture2D pixel, Rectangle screen, Rectangle src, float time)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Color astralRed = default(Color);
		((Color)(ref astralRed))._002Ector(237, 93, 83);
		Color astralCyan = default(Color);
		((Color)(ref astralCyan))._002Ector(66, 189, 181);
		float t = MathF.Sin(time * 1.5f) * 0.5f + 0.5f;
		sb.Draw(pixel, screen, (Rectangle?)src, Color.Lerp(astralRed, astralCyan, t) * intensity);
		return true;
	}

	private static bool DrawToxicWavesTint(float intensity, SpriteBatch sb, Texture2D pixel, Rectangle screen, Rectangle src, float time)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		sb.Draw(pixel, screen, (Rectangle?)src, new Color(30, 80, 20) * intensity * 0.4f);
		Texture2D noise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Perlin", (AssetRequestMode)1).Value;
		for (int layer = 0; layer < 3; layer++)
		{
			float scrollSpeed = (float)(layer + 1) * 0.4f;
			float scrollX = time * scrollSpeed * 180f % (float)noise.Width;
			float scrollY = MathF.Sin(time * 0.6f + (float)layer * 1.2f) * 25f;
			float layerAlpha = intensity * (0.3f - (float)layer * 0.07f);
			Color toxicColor = new Color(60, 130, 40) * layerAlpha;
			float scaleX = 1.5f + (float)layer * 0.5f;
			float scaleY = (float)Main.screenHeight / (float)noise.Height * 1.3f;
			float yPos = (float)(-Main.screenHeight) * 0.15f + scrollY + (float)layer * 50f;
			for (int x = -(int)scrollX - noise.Width; x < Main.screenWidth + noise.Width * 2; x += (int)((float)noise.Width * scaleX))
			{
				sb.Draw(noise, new Vector2((float)x, yPos), (Rectangle?)null, toxicColor, 0f, Vector2.Zero, new Vector2(scaleX, scaleY), (SpriteEffects)0, 0f);
			}
		}
		float breathe = MathF.Sin(time * 2f) * 0.5f + 0.5f;
		sb.Draw(pixel, screen, (Rectangle?)src, new Color(50, 60, 10) * intensity * breathe * 0.5f);
		return true;
	}

	private static bool DrawInfestationTint(float intensity, SpriteBatch sb, Texture2D pixel, Rectangle screen, Rectangle src, float time)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		sb.Draw(pixel, screen, (Rectangle?)src, new Color(0, 200, 200) * intensity * 0.4f);
		Texture2D noise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Perlin", (AssetRequestMode)1).Value;
		for (int layer = 0; layer < 3; layer++)
		{
			float scrollSpeed = (float)(layer + 1) * 0.4f;
			float scrollX = time * scrollSpeed * 180f % (float)noise.Width;
			float scrollY = MathF.Sin(time * 0.6f + (float)layer * 1.2f) * 25f;
			float layerAlpha = intensity * (0.3f - (float)layer * 0.07f);
			Color toxicColor = new Color(0, 200, 200) * layerAlpha;
			float scaleX = 1.5f + (float)layer * 0.5f;
			float scaleY = (float)Main.screenHeight / (float)noise.Height * 1.3f;
			float yPos = (float)(-Main.screenHeight) * 0.15f + scrollY + (float)layer * 50f;
			for (int x = -(int)scrollX - noise.Width; x < Main.screenWidth + noise.Width * 2; x += (int)((float)noise.Width * scaleX))
			{
				sb.Draw(noise, new Vector2((float)x, yPos), (Rectangle?)null, toxicColor, 0f, Vector2.Zero, new Vector2(scaleX, scaleY), (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	private static bool DrawScourgeStorm(float intensity, SpriteBatch sb, Texture2D pixel, Rectangle screen, Rectangle src, float time)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		sb.Draw(pixel, screen, (Rectangle?)src, new Color(120, 100, 60) * intensity * 0.3f);
		Texture2D noise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Perlin", (AssetRequestMode)1).Value;
		for (int layer = 0; layer < 3; layer++)
		{
			float scrollSpeed = (float)(layer + 1) * 0.5f;
			float scrollX = time * scrollSpeed * 200f % (float)noise.Width;
			float scrollY = MathF.Sin(time * 0.8f + (float)layer * 1.5f) * 20f;
			float layerAlpha = intensity * (0.35f - (float)layer * 0.08f);
			float scale = 1.5f + (float)layer * 0.5f;
			Color sandColor = new Color(180, 155, 100) * layerAlpha;
			float scaleX = 1.5f + (float)layer * 0.5f;
			float scaleY = (float)Main.screenHeight / (float)noise.Height * 1.3f;
			float yPos = (float)(-Main.screenHeight) * 0.15f + scrollY + (float)layer * 50f;
			for (int x = -(int)scrollX - noise.Width; x < Main.screenWidth + noise.Width * 2; x += (int)((float)noise.Width * scaleX))
			{
				sb.Draw(noise, new Vector2((float)x, yPos), (Rectangle?)null, sandColor, 0f, Vector2.Zero, new Vector2(scaleX, scaleY), (SpriteEffects)0, 0f);
			}
		}
		return true;
	}
}
