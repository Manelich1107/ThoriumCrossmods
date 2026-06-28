using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riff;

public class DevourerRiffSine : BardProjectile
{
	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 1;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<DevourerRiff>())
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
		}
		int targetIndex = (int)((ModProjectile)this).Projectile.ai[0];
		if (targetIndex >= 0 && targetIndex < 255 && ((Entity)Main.player[targetIndex]).active)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[targetIndex]).Center;
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		Texture2D glow = TextureAssets.Extra[89].Value;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Rectangle pixelRect = default(Rectangle);
		((Rectangle)(ref pixelRect))._002Ector(0, 0, 1, 1);
		SpriteBatch spriteBatch = Main.spriteBatch;
		int segments = 160;
		float waveWidth = 120f;
		float waveHeight = 35f;
		float yOffset = -55f;
		float frequency = 2.5f;
		float timeOffset = (float)Main.GameUpdateCount * 0.08f;
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		for (int i = 0; i < segments; i++)
		{
			float progress = (float)i / (float)segments;
			float xOffset = (progress - 0.5f) * 2f * waveWidth;
			float rawWave = (float)Math.Sin(progress * ((float)Math.PI * 2f) * frequency + timeOffset);
			float yWaveOffset = rawWave * waveHeight;
			float fade = EdgeFade(progress);
			float waveBrightness = 0.6f + 0.4f * ((rawWave + 1f) * 0.5f);
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(xOffset, yOffset + yWaveOffset);
			Color outerGlow = new Color(80, 30, 180) * fade * waveBrightness * 0.35f;
			spriteBatch.Draw(glow, pos - Main.screenPosition, (Rectangle?)null, outerGlow, 0f, Utils.Size(glow) / 2f, 0.5f, (SpriteEffects)0, 0f);
			Color midGlow = new Color(160, 70, 255) * fade * waveBrightness * 0.55f;
			spriteBatch.Draw(glow, pos - Main.screenPosition, (Rectangle?)null, midGlow, 0f, Utils.Size(glow) / 2f, 0.22f, (SpriteEffects)0, 0f);
			Color coreColor = new Color(230, 150, 255) * fade * waveBrightness;
			spriteBatch.Draw(pixel, pos - Main.screenPosition, (Rectangle?)pixelRect, coreColor, 0f, Vector2.Zero, 2.5f, (SpriteEffects)0, 0f);
		}
		for (int j = 0; j < segments; j++)
		{
			float progress2 = (float)j / (float)segments;
			float xOffset2 = (progress2 - 0.5f) * 2f * waveWidth;
			float rawWave2 = (float)Math.Sin(progress2 * ((float)Math.PI * 2f) * frequency + timeOffset + 0.9424779f);
			float yWaveOffset2 = rawWave2 * waveHeight * 0.5f;
			float fade2 = EdgeFade(progress2);
			Vector2 pos2 = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(xOffset2, yOffset + yWaveOffset2);
			Color shimmerColor = new Color(200, 100, 255) * fade2 * 0.25f;
			spriteBatch.Draw(glow, pos2 - Main.screenPosition, (Rectangle?)null, shimmerColor, 0f, Utils.Size(glow) / 2f, 0.15f, (SpriteEffects)0, 0f);
		}
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
		static float EdgeFade(float num)
		{
			return MathHelper.Clamp(num * 8f, 0f, 1f) * MathHelper.Clamp((1f - num) * 8f, 0f, 1f);
		}
	}
}
