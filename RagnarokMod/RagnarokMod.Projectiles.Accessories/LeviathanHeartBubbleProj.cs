using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Buffs;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.Accessories;

public class LeviathanHeartBubbleProj : ModProjectile
{
	private const int Resolution = 64;

	private const float BaseRadius = 36f;

	private const int PopDuration = 20;

	private static readonly Color TealColor = new Color(0, 180, 160);

	private static readonly Color PurpleColor = new Color(160, 40, 220);

	private bool isPopping = false;

	private int popTimer = 0;

	public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

	private ref float TimeAlive => ref ((ModProjectile)this).Projectile.ai[0];

	private ref float IsCorrupted => ref ((ModProjectile)this).Projectile.ai[1];

	private Color BubbleColor => (IsCorrupted == 1f) ? PurpleColor : TealColor;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 9999;
	}

	public override void AI()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (isPopping)
		{
			popTimer++;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			if (popTimer >= 20)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else if (!((IsCorrupted == 1f) ? player.HasBuff(ModContent.BuffType<LeviathanHeartBubbleCorrupted>()) : player.HasBuff(ModContent.BuffType<LeviathanHeartBubble>())))
		{
			isPopping = true;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			TimeAlive += 1f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float opacity;
		float radiusScale;
		if (isPopping)
		{
			float t = (float)popTimer / 20f;
			opacity = 1f - t;
			radiusScale = 1f + t * 0.6f;
		}
		else
		{
			opacity = Math.Min(TimeAlive / 30f, 1f);
			radiusScale = 1f;
		}
		DrawBubble(Main.spriteBatch, ((Entity)player).Center, opacity, radiusScale);
		return false;
	}

	private void DrawBubble(SpriteBatch spriteBatch, Vector2 center, float opacity, float radiusScale)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		Color outerColor = BubbleColor * opacity;
		Color innerColor = Color.Lerp(BubbleColor, Color.White, 0.5f) * opacity * 0.4f;
		DrawWobblyRing(spriteBatch, center, 36f, radiusScale, outerColor, 2f, 1f);
		DrawWobblyRing(spriteBatch, center, 25.199999f, radiusScale, innerColor, 1f, 0.75f);
		if (!isPopping || popTimer < 10)
		{
			DrawSheen(spriteBatch, center, opacity * (isPopping ? (1f - (float)popTimer / 20f) : 1f));
		}
		if (isPopping)
		{
			float t = (float)popTimer / 20f;
			for (int i = 0; i < 12; i++)
			{
				float angle = (float)i / 12f * ((float)Math.PI * 2f);
				float innerR = 36f * (0.8f + t * 0.3f);
				float outerR = 36f * (1f + t * 1.2f);
				Vector2 start = center - Main.screenPosition + new Vector2((float)Math.Cos(angle) * innerR, (float)Math.Sin(angle) * innerR);
				Vector2 end = center - Main.screenPosition + new Vector2((float)Math.Cos(angle) * outerR, (float)Math.Sin(angle) * outerR);
				DrawLine(spriteBatch, start, end, BubbleColor * (1f - t), 1.5f);
			}
		}
	}

	private void DrawWobblyRing(SpriteBatch spriteBatch, Vector2 center, float radius, float radiusScale, Color color, float thickness, float wobbleScale)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] points = (Vector2[])(object)new Vector2[65];
		for (int i = 0; i <= 64; i++)
		{
			float angle = (float)i / 64f * ((float)Math.PI * 2f);
			float wobble1 = (float)Math.Sin(angle * 2f + TimeAlive * 0.015f) * 1.5f * wobbleScale;
			float wobble2 = (float)Math.Sin(angle * 3f - TimeAlive * 0.022f) * 0.8f * wobbleScale;
			float r = (radius + wobble1 + wobble2) * radiusScale;
			points[i] = center - Main.screenPosition + new Vector2((float)Math.Cos(angle) * r, (float)Math.Sin(angle) * r);
		}
		for (int j = 0; j < points.Length - 1; j++)
		{
			DrawLine(spriteBatch, points[j], points[j + 1], color, thickness);
		}
	}

	private void DrawSheen(SpriteBatch spriteBatch, Vector2 center, float opacity)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		float sheenAngle = 3.926991f;
		float sheenDist = 12.599999f;
		Vector2 sheenCenter = center - Main.screenPosition + new Vector2((float)Math.Cos(sheenAngle) * sheenDist, (float)Math.Sin(sheenAngle) * sheenDist);
		Color sheenColor = Color.White * opacity * 0.35f;
		float rx = 7f;
		float ry = 3.5f;
		for (int i = 0; i < 32; i++)
		{
			float a = (float)i / 32f * ((float)Math.PI * 2f);
			Vector2 edge = sheenCenter + new Vector2((float)Math.Cos(a) * rx, (float)Math.Sin(a) * ry);
			DrawLine(spriteBatch, sheenCenter, edge, sheenColor, 1f);
		}
	}

	private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 edge = end - start;
		float angle = (float)Math.Atan2(edge.Y, edge.X);
		float length = ((Vector2)(ref edge)).Length();
		spriteBatch.Draw(TextureAssets.MagicPixel.Value, start, (Rectangle?)new Rectangle(0, 0, 1, 1), color, angle, Vector2.Zero, new Vector2(length, thickness), (SpriteEffects)0, 0f);
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float opacity;
		if (isPopping)
		{
			float t = (float)popTimer / 20f;
			opacity = 1f - t;
		}
		else
		{
			opacity = Math.Min(TimeAlive / 30f, 1f);
		}
		DrawSheen(Main.spriteBatch, ((Entity)player).Center, opacity);
	}
}
