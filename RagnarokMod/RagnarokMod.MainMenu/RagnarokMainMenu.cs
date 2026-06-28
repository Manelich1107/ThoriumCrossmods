using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace RagnarokMod.MainMenu;

public class RagnarokMainMenu : ModMenu
{
	public class Particle
	{
		public Vector2 Position;

		public Vector2 Velocity;

		public float Scale;

		public float Alpha;

		public float AlphaDecay;

		public Color Color;

		public int Life;

		public int MaxLife;
	}

	private static List<Particle> Particles = new List<Particle>();

	private static int timer = 0;

	public override string DisplayName => "Ragnarok Style";

	public override Asset<Texture2D> Logo => ModContent.Request<Texture2D>("RagnarokMod/MainMenu/Logo", (AssetRequestMode)2);

	public override Asset<Texture2D> SunTexture => ModContent.Request<Texture2D>("CalamityMod/Backgrounds/BlankPixel", (AssetRequestMode)2);

	public override Asset<Texture2D> MoonTexture => ModContent.Request<Texture2D>("CalamityMod/Backgrounds/BlankPixel", (AssetRequestMode)2);

	public override int Music => MusicLoader.GetMusicSlot("RagnarokMod/Sounds/Music/TitleMusic");

	public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		timer++;
		Texture2D background = ModContent.Request<Texture2D>("RagnarokMod/MainMenu/Background", (AssetRequestMode)2).Value;
		float xScale = (float)Main.screenWidth / (float)background.Width;
		float yScale = (float)Main.screenHeight / (float)background.Height;
		float scale = xScale;
		Vector2 drawOffset = Vector2.Zero;
		if (xScale != yScale)
		{
			if (yScale > xScale)
			{
				scale = yScale;
				drawOffset.X -= ((float)background.Width * scale - (float)Main.screenWidth) * 0.5f + 1f;
			}
			else
			{
				drawOffset.Y -= ((float)background.Height * scale - (float)Main.screenHeight) * 0.5f;
			}
		}
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.UIScaleMatrix);
		spriteBatch.Draw(background, drawOffset, (Rectangle?)null, Color.White, 0f, Vector2.Zero, scale, (SpriteEffects)0, 0f);
		float spawnX = Utils.NextFloat(Main.rand, 0f, (float)Main.screenWidth);
		int life = Main.rand.Next(120, 360);
		Color particleColor = (Utils.NextBool(Main.rand) ? Color.Lerp(new Color(180, 80, 255), new Color(100, 40, 200), Utils.NextFloat(Main.rand)) : Color.Lerp(new Color(220, 150, 255), new Color(255, 200, 255), Utils.NextFloat(Main.rand)));
		Particles.Add(new Particle
		{
			Position = new Vector2(spawnX, (float)Main.screenHeight + 10f),
			Velocity = new Vector2(Utils.NextFloat(Main.rand, -0.6f, 0.6f), Utils.NextFloat(Main.rand, -3f, -1.2f)),
			Scale = Utils.NextFloat(Main.rand, 0.25f, 0.5f),
			Alpha = 0f,
			AlphaDecay = 1f / (float)life,
			Color = particleColor,
			Life = 0,
			MaxLife = life
		});
		Texture2D glow = TextureAssets.Extra[89].Value;
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.UIScaleMatrix);
		for (int i = Particles.Count - 1; i >= 0; i--)
		{
			Particle p = Particles[i];
			float lifeRatio = (float)p.Life / (float)p.MaxLife;
			float alpha = MathHelper.Clamp(lifeRatio * 5f, 0f, 1f) * MathHelper.Clamp((1f - lifeRatio) * 3.3f, 0f, 1f);
			p.Velocity.X += (float)Math.Sin((float)p.Life * 0.05f + (float)i) * 0.02f;
			p.Position += p.Velocity;
			p.Life++;
			if (p.Life >= p.MaxLife || p.Position.Y < -20f)
			{
				Particles.RemoveAt(i);
			}
			else
			{
				spriteBatch.Draw(glow, p.Position, (Rectangle?)null, p.Color * alpha, 0f, Utils.Size(glow) * 0.5f, p.Scale, (SpriteEffects)0, 0f);
			}
		}
		drawColor = Color.White;
		Main.time = 27000.0;
		Main.dayTime = true;
		float pulse = 1f + (float)Math.Sin((float)timer * 0.04f) * 0.015f;
		float strongPulse = MathHelper.Clamp((float)Math.Sin((float)timer * 0.008f) * 0.5f + 0.5f, 0f, 1f);
		strongPulse = (float)Math.Pow(strongPulse, 6.0);
		pulse += strongPulse * 0.04f;
		Texture2D logoGlow = ModContent.Request<Texture2D>("CalamityMod/Backgrounds/BlankPixel", (AssetRequestMode)2).Value;
		Vector2 logoPos = default(Vector2);
		((Vector2)(ref logoPos))._002Ector((float)Main.screenWidth / 2f, 100f);
		Color glowColor = new Color(120, 50, 220) * (0.3f + strongPulse * 0.4f);
		spriteBatch.Draw(logoGlow, logoPos, (Rectangle?)null, glowColor, 0f, Utils.Size(logoGlow) * 0.5f, new Vector2((float)((ModMenu)this).Logo.Value.Width * pulse * 1.2f, (float)((ModMenu)this).Logo.Value.Height * pulse * 0.5f), (SpriteEffects)0, 0f);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.UIScaleMatrix);
		spriteBatch.Draw(((ModMenu)this).Logo.Value, logoPos, (Rectangle?)null, drawColor, 0f, Utils.Size(((ModMenu)this).Logo.Value) * 0.5f, pulse, (SpriteEffects)0, 0f);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.UIScaleMatrix);
		return false;
	}
}
